# ADR-0004: Global-Option Identity (Shared Root-Owned, Define-Once Reference-Everywhere)

**Status**: Accepted (per Vitruvius decision B; per-run lifetime; OwnerCommand/BindTarget split and precedence pinned below).

## Context

Global-option handling fans out across the parser pipeline instead of living in one place. The promotion decision lives in `CommandHierarchyBuilder.DetermineGlobalOptions` (`src/ApplicationBuilderHelpers/CommandLineParser/CommandHierarchyBuilder.cs:218-286`), the built-in `--help` global lives in `AddBuiltInGlobalOptions` (`:346-387`), the per-run initializer comparison lives in `InitializerValuesEqual` (`:296-325`), and copies are frozen in `CreateGlobalOptionCopy` (`:414-434`). Each command exposes its effective scope through the `AllOptions` ref-dedup view (`src/ApplicationBuilderHelpers/CommandLineParser/SubCommandInfo.cs:64-88`), which walks `Options` plus `IsGlobal`/`IsInherited` parent options and dedups by reference (`HashSet<SubCommandOptionInfo>`). The merge sites read that view: parse (`ArgumentParser.cs:92`), bind (`ValueBinder.cs:25-28,34-40`), validate (`ParameterValidator.cs:18`), completion (`CompletionEngine.cs:48,56,64,74`), execute (`CommandExecutor.cs:288`), and help (`HelpFormatter.cs:163`), with help default-value fallback at `HelpFormatter.cs:767-778`.

Lifetime is per-run only: each `BuildCommandHierarchy` resolves a fresh per-run instance so type-registered commands cannot leak bound values across runs, while caller-supplied instance registrations keep identity (`CommandHierarchyBuilder.cs:42-45`, materialized at `:46-64`).

The observed behavior being pinned (per Hopper/Parker, caller-provided): single identity, last-wins scalar, `Ordinal` (case-sensitive) keys, tightened promotion gate (`EnvironmentVariable` / initializer / `IsCaseSensitive` / `Description`), with `DuplicateOptionTests` revised to match.

## Decision

Adopt decision B — shared root-owned identity via the `AllOptions` ref-dedup view:

- Promotion stays where it is (`DetermineGlobalOptions`, `CommandHierarchyBuilder.cs:240-281`): an option present on **all** concrete commands with an identical signature is marked `IsGlobal`/`IsInherited` and one frozen copy is added to `RootCommand.Options` (`:270-278`).
- The promotion gate is tightened — all of: `PropertyType`, `IsRequired`, `IsSecret`, `ShortName`, `LongName`, `EnvironmentVariable` (`StringComparison.Ordinal`), `IsCaseSensitive`, `Description` (`StringComparison.Ordinal`), live initializer values (`InitializerValuesEqual`, `:296-325`), and `ValidValues` element-wise (`ArraysEqual`, `:330-341`) must match (`:248-258`). Any divergence stays local.
- Copies are frozen snapshots: `CreateGlobalOptionCopy` (`:414-434`) copies `Property`/`PropertyType`/names/`Description`/`IsRequired`/`EnvironmentVariable`/`IsCaseSensitive`/`IsSecret`/`DefaultValue`, defensively copies `ValidValues`, sets `IsGlobal`/`IsInherited`, and preserves `OwnerCommand` at the definition site — the caller sets `BindTarget` to the scope holding the copy (root at `:277`, per-command help copies at `:378`).
- `OwnerCommand` re-homes to the definition site; `BindTarget` records the copy-holding scope. Definition-site nodes set both to the owner (`SubCommandOptionInfo.cs:129-130,163-164`); the split is documented on the properties (`SubCommandOptionInfo.cs:99-107`). Help default-value lookup reads definition-site first, then the copy-holding scope, then the legacy scan (`HelpFormatter.cs:767-778`) — definition-site-first coincides with the legacy first-scan-hit for identical globals, so step 1 is behavior-preserving.
- Keys are case-sensitive throughout: canonical-key dedup/merge uses `StringComparison.Ordinal`/`StringComparer.Ordinal` (`ParseResult.cs:24,36-38,73`; key def at `:59-60`; sole identity reader at `:92-117`) and `StringComparer.Ordinal` grouping (`ValueBinder.cs:34-36`, identity via resolver at `:38-40`, display fallback via `GetCanonicalOptionKey` at `:102-103`); long/short token matching is `Ordinal` (`SubCommandOptionInfo.cs:368,377,382,388,392,405,414,423,425,435`, `FindNoValueBase` at `:362-369`).
- Precedence is pinned: scalar repeats are last-wins — `AddOptionValue` evicts prior canonical-key entries before appending (`ParseResult.cs:31-43`); collections accumulate and bind from the merged list (`ValueBinder.cs:41,47-63`); merged values decide CLI-wins via `TryGetMergedOptionValues` (`ParseResult.cs:67-77`, sole value reader); identity comes from the sole identity reader `TryGetCanonicalIdentityOption` (`ParseResult.cs:92-117`); environment-variable fallback applies only when no merged CLI value exists and the env value is not null-or-whitespace (`EnvVarFallback.cs:29-35`), applied per `AllOptions` scope before binding (`ValueBinder.cs:25-28`).

## Options Considered

- **B — shared root-owned identity via `AllOptions` ref-dedup view (chosen)**: one logical option, many scope-local references; matches the existing `AllOptions` consumers without a merge choke point.
- **C — centralize merge choke / throwaway-only (rejected)**: routing every merge through one choke, or treating globals as throwaway copies, was rejected per Vitruvius — it discards the definition-site identity `OwnerCommand`/`BindTarget` preserves and adds a coupling point the merge sites do not need.

## Industry Precedent

Per Curie (caller-provided): System.CommandLine recursive option propagation, Spectre.Console.Cli inherited settings, and Click context-passed shared options all treat a global as one logical definition visible in every scope; argparse `parents=` (copy-into-each-parser) is the copy outlier this ADR does not follow.

## Consequences

- Define once, reference everywhere within a run: identical-on-every-command options share one logical identity surfaced per scope through `AllOptions`; divergent signatures stay local and never merge.
- No cross-run leakage: sharing is within-run only (`CommandHierarchyBuilder.cs:42-45`); the next `RunAsync` rebuilds fresh per-run nodes.
- Precedence contract: last-wins scalar, accumulate multi, explicit CLI beats env fallback, fallback only when absent.
- Matching stays case-sensitive (`Ordinal`); help default display resolves definition-site first (`HelpFormatter.cs:771-774`).
- Contract pinned by the revised `DuplicateOptionTests` (caller-provided; not re-run under docs-only restraint).
- #470 exception: satisfied-required bare repeat fails `MissingRequired` — see ADR-0005.

## Hardening #482 (behavior-preserving)

- `TryGetCanonicalIdentityOption` (`ParseResult.cs:92-117`) is the sole identity reader for one logical (canonical-key) group: P1 returns the first `TargetCommand.AllOptions` node in walk order whose canonical key matches (the target command's own copy, which sorts before inherited globals); P2 falls back to the first `OptionValues` key in encounter order, preserving prior `GroupBy`/`SelectMany` behavior. It returns an existing node and never synthesizes one; `OwnerCommand`/`BindTarget` are carried read-only. `TryGetMergedOptionValues` (`:67-77`) stays the sole value reader. `GetCanonicalOptionKey` (`:59-60`) is unchanged, as is the `BareOptionOccurrences` ledger (`:24,42,51`).
- This accessor is not the rejected option-C centralize/throwaway choke above: it preserves the definition-site identity `OwnerCommand`/`BindTarget` carries instead of discarding it, and merges values from all copy identities rather than treating copies as throwaway.
- Merged-list ordering contract (pinned in the accessor doc): encounter order preserved, scalars last-wins via `AddOptionValue` eviction unchanged, no re-sort.

## #487 follow-up (rebased onto origin/master, master-wins)

- Promotion gate re-key kept from #487: `ReadInitializerValue` (`CommandHierarchyBuilder.cs:346`) reads off the registration holder keyed by the option property's declaring type, fail-closed via the `InitializerValuesUnreadable` sentinel when the holder is unknown, ambiguous, missing, or unreadable; `FindHolder` (`:393`) returns null on no match or multiple matches. `OwnerCommand`/`BindTarget` split restored verbatim from master (definition-site first).
- Help default-value layer kept from #487: `GetOptionDefaultValue` (`HelpContentProvider.cs:407`) keeps master's OwnerCommand-first then BindTarget-second chain verbatim and layers only a declaring-type-holder fallback (snapshot-first, live only when `!IsInstanceRegistration`) replacing the trailing legacy `_allCommands` scan; the `_allCommands` field stays stored and the local `FindHolder` (`:481`) keeps its concrete-command-type key with the divergence from the gate documented on it.
- Definition-site nodes set both `OwnerCommand` and `BindTarget` to the owner (`SubCommandOptionInfo.cs:129-130,163-164`); the split stays documented on the properties (`:97-107`).

## #762 follow-up (behavior-preserving cleanup)

- `ReadInitializerValue` now resolves the holder-reflected property before the registration-snapshot lookup, matching `ReadSharedBaseValue`; both paths share `CommandReflectionCache.ResolveHolderProperty`, which canonicalizes to the `Walk` declaration so instance snapshot and mutation keys match. An attribute-less shadow or an independent `new` declaration cannot redirect a base descriptor, and a fully private base declaration fails closed. An option-bearing override can resolve to the derived accessor. An independent `new` declaration that carries its own `[CommandOption]` stays a separate option.
- `OptionDefaultResolver` owns omitted-option defaults for help and binding. The unused `allCommands` plumbing (`HelpContentProvider` → `HelpFormatter` → `HelpVersionGateway` → `CommandLineParser`) is removed, so the #487 note above about `_allCommands` staying stored no longer describes the code.

## #764 follow-up (materialized collection equality)

- Promotion and help share `InitializerValueEquality.ValuesEqual` (`src/ApplicationBuilderHelpers/Models/InitializerValueEquality.cs`). Promotion separately gates on an identical `PropertyType`; the shared equality boundary compares only the initializer values captured at registration/build time.
- Only an exact runtime `List<T>` compares element-wise: not `Collection<T>`, `ReadOnlyCollection<T>`, `ArrayList`, a custom `IList`, or a `List<T>` subclass. Both values must share the same runtime type (and element type); the comparison checks count, indexer order, and element `Equals`.
- `T[]` keeps its fast path: both values must be arrays, compared by length, index order, and element `Equals`; an array never matches a `List<T>`. An interface-typed property declared as a supported collection shape (`IEnumerable<T>`, `ICollection<T>`, or `IList<T>`) participates when its initializer is an array or exact runtime `List<T>`. An inherited shared-base `List<T>` initializer therefore promotes like the equivalent `T[]`.
- Lazy (`yield`/LINQ), custom, or unordered `IEnumerable`-implementing collection initializers stay command-local under automatic promotion, so no root-owned global copy is created for them.
- "Collections stay exempt and accumulate" in `docs/advanced.md#global-options` describes duplicate/repeat semantics under strict mode, not a promotion exclusion. A collection option still promotes when its captured initializer values match under the boundary above.
- Deferred follow-up: `CloneIfArray` deliberately remains array-only in this PR. The snapshot sites (`TypedCommandHolder.cs:71`, `CommandHierarchyBuilder.cs:417`, `OptionDefaultResolver.cs:472`) retain a `List<T>` reference rather than a cloned list. This is safe to sequence later because binding replaces collection values with new instances, and this diff introduces no new mutation path.

> **Updated by ADR-0025 (#793):** the canonical-key identity and merge described
> in Decision and Hardening #482 above is superseded by logical option identity.
> `GetLogicalOptionKey` distinguishes promoted-global groups, inherited/shared
> property declarations, and the same option definition; `GetCanonicalOptionKey`
> remains for naming, display, ordering, and registry/matching keys only. Target
> option consumers use `SubCommandInfo.BindableOptions` for property
> bindability, including concrete-root shadow rules in ADR-0025. The historical
> lines above remain as the pre-#793 record. Current behavior lives in
> [Advanced Topics](../advanced.md#global-options) and
> [Commands](../commands.md#option-settings), then
> [ADR-0025](0025-pre-child-option-identity.md).
