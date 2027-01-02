# ADR 0025: Pre-Child Option Identity (Reading B, #793)

**Status**: Accepted (issue #793, Reading B).

Supersedes the canonical-key identity and merge described in ADR-0004b
(`0004b-global-option-identity.md`, Decision and Hardening #482) without
rewriting its body; ADR-0004b carries a pointer note. ADR-0004b's promotion
gate, `OwnerCommand`/`BindTarget` holding-scope split, and precedence rules
stand. ADR-0005b's satisfied-required bare-repeat policy stands; only its
ledger key moves from canonical key to logical option.

## Context

ADR-0004b pinned global-option identity through the `AllOptions` ref-dedup
view, but the parser still keyed dedup, merging, occurrence counts, required
satisfaction, and binding by `GetCanonicalOptionKey` (`ParseResult.cs:59-60`,
long name else short name else property name). Distinct local declarations with
the same display name therefore shared one key. A pre-child option consumed on
an ancestor passed to a leaf whenever the leaf had any option with that
canonical key — including a separate local declaration with the same name — and
its value could satisfy the leaf's `Required`, count toward strict-mode
duplicates, merge into collections, or bind the leaf property through the
leaf's declaration. Non-owning leaves already rejected the same token as
`Unknown option` with a leaf-scoped footer.

Issue #793 chooses Reading B: a pre-child option consumed on an ancestor passes
only when it is logically identical to an option on the final command.
Otherwise it rejects as `Unknown option: --name` (exit `2`) with a leaf-scoped
footer, even when the leaf declares a distinct option with the same name. Valid
leaf usage after the child name, promoted globals before and after the child
name on commands that can bind them, and the existing different-key
parent-local rejection stay unchanged.

Validation of the first Reading B pass found a High root-target regression: the
unfiltered `AllOptions` view can contain promoted leaf globals whose property
declaration belongs to a leaf command, so a concrete root target could resolve,
validate, help-list, complete, or duplicate-count options that cannot bind its
command type. The implementation therefore adds a target-bindability view and
the concrete-root rules below. Reading B itself is unchanged.

## Decision

- **Logical option identity** — `ParseResult.GetLogicalOptionKey`
  (`ParseResult.cs:62-70`) is the sole identity key:
  1. **Promoted-global group/root token** — when `GlobalGroupToken`
     (`SubCommandOptionInfo.cs:41`) is set, it is a per-group object reference
     shared by every promoted definition, the leaf-promoted copy stored in
     `RootCommand.Options`, and an existing root option that joins the group by
     equivalent signature. `DetermineGlobalOptions`
     (`CommandHierarchyBuilder.cs:234-321`) scans non-root concrete commands
     (`_allCommands.Values.Where(c => c.HasImplementation)`, `:243`), creates
     the token, assigns it to every option in the promoted group and to other
     options with a promoted property declaration (`:273-290`), and reuses an
     existing root option with the same token or an equivalent signature
     (`:294-316`); `CreateGlobalOptionCopy` carries the token
     (`:600-620`). Built-in `--help` copies share their own group token and
     `IsBuiltInHelp` (`AddBuiltInGlobalOptions`, `:476-524`;
     `SubCommandOptionInfo.cs:43`).
  2. **Inherited/shared property declaration** — otherwise
     `(Property.DeclaringType, Property.Name)` (`ParseResult.cs:66-68`), so one
     declaration is the same logical option on every command that shares it,
     promoted or not.
  3. **Same option definition/reference** — otherwise the `SubCommandOptionInfo`
     reference itself (`ParseResult.cs:69`).
- **Canonical key only for naming/display/matching** — `GetCanonicalOptionKey`
  (`ParseResult.cs:59-60`) stays for global-registry and debug keys
  (`CommandHierarchyBuilder.cs:231,292,318`), deterministic bind order and
  display fallback (`ValueBinder.cs:24,237`), and display naming. It no longer
  decides identity, merge, duplicate counts, required satisfaction, binding
  lookup, or duplicate-short grouping. Option token matching stays direct
  `Ordinal` name matching (`SubCommandOptionInfo`).
- **Bindable target options** — `SubCommandInfo.BindableOptions`
  (`SubCommandInfo.cs:35-80`) is the scope view for a concrete target command:
  own options and ancestor global/inherited options are included only when
  `Property.DeclaringType` is assignable to the target command type
  (`IsBindableTo`, `:71-80`); built-in `--help` is exempt via `IsBuiltInHelp`
  (`SubCommandOptionInfo.cs:43`). `AllOptions` remains the unfiltered syntax
  view used intentionally by the path walk (`OptionScopeAuthority.cs:11-22`)
  and combined-short cluster expansion (`ArgumentParser.cs:399-406`, preserving
  `ClusterPathWalkTests` path-walk/surplus behavior). Post-route non-cluster
  option matching, extraction, and error handling use `BindableOptions`
  (`ArgumentParser.cs:230`); both guards call
  `ThrowOnUnbindablePathOption` (`ArgumentParser.cs:89,462,650-679`) to reject
  any stored option with no logically identical bindable target option.
  Path-walk value checks, guard/diagnostic candidates, reserved misuse and
  pre-separator scans (`ArgumentParser.cs:65,650-679,736,742,762,793,902`),
  duplicate, required, and bare checks (`ParameterValidator.cs:15-87`),
  environment and default fallback plus binding
  (`ValueBinder.cs:15-60,118-135`), dangling detection
  (`DanglingValuedOptionPolicy.cs:31-45`), help
  (`HelpContentProvider.cs:35,150,309,481`), completion
  (`CompletionEngine.cs:44,53,61,70`), and duplicate-short validation
  (`CommandHierarchyBuilder.cs:581-598`) use `BindableOptions`.
- **One logical-key ledger and read path** — `BareOptionOccurrences` and
  `ValuedOptionOccurrenceCounts` key by `object` (`ParseResult.cs:18-21`);
  `AddOptionValue` evicts, merges, counts, and records bare marks by logical
  key (`:24-57`); `TryGetMergedOptionValues` (`:72-82`) and
  `TryGetBindableTargetOption` (`:84-100`, searches `BindableOptions` by
  logical key) use it. Production resolution uses `TryGetBindableTargetOption`
  plus `GetLogicalOptionKey`; `TryGetLogicalIdentityOption` and its
  stored-encounter fallback were removed from `ParseResult`.
  `ValueBinder`, `ParameterValidator`, `ArgumentParser` satisfied-key tracking
  (`ArgumentParser.cs:917,940,945,966,994,996`),
  `DanglingValuedOptionPolicy`, and synthetic-node global copying
  (`CommandHierarchyBuilder.cs:139-146`) follow logical keys. The former
  `TryGetCanonicalIdentityOption` reader is removed.
- **Reading B guard before conversion, duplicate, required, and validation** —
  after the path walk and before help/version routing, command miss/unknown
  gates, option/argument parsing, and conversion/validation,
  `ArgumentParser.ThrowOnUnbindablePathOption`
  (`ArgumentParser.cs:650-679`, called after the path walk at `:89` and after
  post-route argument processing at `:462`) checks every stored option against
  `TargetCommand.BindableOptions` by logical key. Only an abstract root without
  implementation (`IsRoot && !HasImplementation`, `:652-654`) skips this
  check; a concrete root checks bindable options (`:660-662`). A miss throws
  `CommandErrorKind.UnknownOption`, exit `2`,
  `Unknown option: <blamed spelling>` (name only; value never echoed; optional
  did-you-mean suggestion), with
  `CommandName = result.TargetCommand.FullCommandName`, so a leaf target scopes
  the footer to the leaf and a concrete root gets the root/global footer.
  There is no bypass for a distinct same-named leaf declaration or a
  non-bindable promoted copy. The guard precedes type conversion, duplicate
  detection, required checks, and value validation, so invalid values, missing
  required options, and strict duplicates are not reported; trailing
  `--help`/`--version` does not forgive the unknown option, matching the
  existing non-owning-leaf pins.
- **Promotion and concrete-root shadow/bindability** — Promotion scans
  non-root concrete commands (`CommandHierarchyBuilder.cs:243`); the unnamed
  concrete `RootCommand` is not in `_allCommands` and is handled separately. A
  root declaration with a matching signature joins the promoted group and is
  reused as the root copy (`:294-309`). A divergent root-local declaration with
  the same spelling stays root-local, and a separate leaf-owned global copy is
  added to `RootCommand.Options` (`:311-316`). Root-local options win the
  path-walk match at the root (`ArgumentParser.cs:41-47`), so they shadow the
  same-spelling promoted global at the root; a promoted-only alias the
  root-local option does not declare (for example a leaf-only short flag) is
  still non-bindable and rejects as `Unknown option` at the root. Because a
  promoted copy carries the promoted leaf property, `BindableOptions` excludes
  it on a concrete root target. With no root declaration, a leaf-owned promoted
  global is therefore omitted from concrete-root help and completion, ignored
  by root duplicate, required, environment, default, validation, and binding
  passes, and rejected on root-only use as `Unknown option` (exit `2`,
  root/global footer). Leaves still bind their own declaration, and a promoted
  global still passes before or after a child name to a leaf that binds it.
- **Short-name validation uses bindable logical groups** — duplicate-short
  validation groups `BindableOptions` by logical identity, not by canonical
  key (`CommandHierarchyBuilder.cs:581-598`). A root-local option and a
  separate promoted leaf copy can coexist with the same short name because each
  target sees only its bindable declaration; two distinct logical options
  bindable to the same command still conflict.
- **Combined-short cluster bindability and ambiguity** — Cluster syntax still
  expands against `TargetCommand.AllOptions` (`ArgumentParser.cs:399-406`) to
  preserve existing path-walk/surplus behavior, then the post-route guard
  (`:462`, `ThrowOnUnbindablePathOption` `:650-679`) rejects any
  cluster-resolved member that is not logically identical and bindable to the
  target as `Unknown option: -<short>` (exit `2`) before validation, binding,
  environment/default fallback, or execution. A non-bindable member cannot
  consume a following child/value token and is never silently dropped; a
  pinned pre-child surplus word that already fails argument processing keeps
  that surplus error first (`ClusterPathWalkTests`). Ambiguity checks only
  known bindable shorts at the target (`FindValuedNotLastLetter`, `:605-624`,
  called with `bindableByShort` at `:523`): a valued short followed by exactly
  one bindable known short fails (exit `2`), while a non-bindable short is
  treated as attached value (root valued `-x` plus leaf-only non-bindable `-g`:
  root `-xg` binds `x="g"`; when both are bindable, ambiguity remains).
- **Pass rules** — a pre-child occurrence binds only when the final command has
  a logically identical bindable option: promoted global, same inherited/shared
  declaration, or same option definition. Promoted globals on a bindable target
  merge pre-child and after-child occurrences: scalar repeats stay last-wins,
  strict mode counts occurrences across the whole command line, and collections
  accumulate in encounter order. Leaf-first usage after the child name is
  unchanged and binds only the leaf's own declaration. A different-key
  ancestor-local option is rejected at the guard.
- **Distinct local declarations never merge** — non-promoted local declarations
  with the same name stay separate logical options: they never share values,
  collections, defaults, environment fallbacks, `Required` satisfaction, or
  strict-mode duplicate counts. Pre-child rejection leaves both declarations
  and the leaf default untouched.

## Consequences

- `myapp --config=x.json test mytarget` where the root and `test` declare
  separate local `--config` options now exits `2` with `Unknown option:
  --config` and the `test` leaf footer (previously exit `0` binding the leaf).
  `RootValuedOptionLeafScopeTests.RootValuedOption_BeforeOwningLeaf_Binds` is
  re-pinned as
  `RootValuedOption_BeforeLeafWithDistinctDeclaration_ReportsUnknownOption`.
- Non-owning leaf rejection is unchanged: a pre-child option ahead of a leaf
  with no such option stays `Unknown option` (exit `2`) with the leaf-scoped
  footer, including response-file expansion and trailing help/version.
- Same-key pre-child input followed by trailing `--help` or `--version` now
  rejects as `Unknown option` with the leaf footer, consistent with those
  non-owning-leaf pins, instead of being forgiven or bound.
- Pre-child rejection beats leaf conversion (`InvalidValue`), strict duplicate
  (`DuplicateOption`), and missing-required (`MissingRequired`) errors.
- Root shadow: a divergent root-local option keeps root invocations and root
  help (one visible row, root-local description), while leaves see only their
  promoted declaration and leaf help shows the promoted global. Pre-child root
  use of the divergent local option onto a leaf rejects as `Unknown option`
  with the leaf footer.
- Root with a matching declaration joins the promoted group and binds at the
  root. Root with no declaration ignores a leaf-owned promoted global on bare
  execution (no false `MissingRequired`, no leaf environment/default applied),
  omits it from concrete-root help/completion, and rejects root-only explicit
  use of its long or short alias as `Unknown option` (exit `2`, no value
  echoed, no reflection fault). Leaves still bind that global, including from
  environment.
- A promoted-only alias at a root with a divergent root-local declaration
  rejects as `Unknown option`. Root-local options and promoted leaf copies may
  share a short name without a hierarchy conflict; distinct logical options
  bindable to the same command still fail duplicate-short validation.
- Combined-short clusters resolve bindability after cluster expansion: a
  non-bindable member reports `Unknown option: -<short>` (exit `2`) before
  validation, binding, environment/default fallback, or execution, and cannot
  consume a following child/value token or disappear silently. A pinned
  pre-child surplus word that already fails argument processing keeps that
  surplus error. Cluster ambiguity counts only known bindable shorts at the
  target; a non-bindable short acts as attached value.
- Promoted globals still pass before or after the child name to leaves that
  bind them; scalar repeats stay last-wins (strict mode reports `DuplicateOption`
  across pre-child and after-child occurrences), and collection occurrences
  accumulate in encounter order.
- Leaf-first behavior is unchanged: valid leaf usage binds the leaf, leaf
  defaults and environment fallbacks stay leaf-local, a bare repeated required
  option still fails `MissingRequired`, invalid leaf values still fail
  `InvalidValue`, and help/version rendering is unchanged.
- Pinned by `PreChildOptionIdentityTests`
  (`src/ApplicationBuilderHelpers.Test.Cli.UnitTest/PreChildOptionIdentityTests.cs`):
  divergent parent/leaf identity, type/flag/collection/default/env splits,
  strict duplicate ordering, trailing help/version rejection, promoted-global
  pre-child/leaf spellings and merging, shared inherited declaration, synthetic
  grouping nodes, root-local acceptance, root divergent pre-child rejection,
  and non-promoted shared-base pre-child binding. `RootShadowOptionTests`
  (`src/ApplicationBuilderHelpers.Test.Cli.UnitTest/RootShadowOptionTests.cs`)
  pins concrete-root shadow, environment/required boundaries, root
  help/completion filtering, root-only alias rejection, same-short coexistence,
  cluster bindability/ambiguity rows, and promoted-global grouping passes.
  `ClusterPathWalkTests` pins the pre-child surplus precedence.
  `RootValuedOptionLeafScopeTests`, `MergedCopyBindPreferenceTests`, and
  `ClusterPathWalkTests` cover the distinct-declaration root row and the
  bindable logical identity reader (no stored-only fallback).

## Residual risk and follow-up

- `_globalRegistry` (`CommandHierarchyBuilder.cs:22-24`) is still keyed by
  canonical key (`GetCanonicalOptionKey`) with `TryAdd` first-win
  (`:231,318`), and the path walk scans its values by token match
  (`ArgumentParser.cs:43`). This is pre-existing and outside the Reading B
  identity change: if two distinct promoted global groups ever share a
  canonical key, registry lookup/first-win depends on insertion order rather
  than logical identity. Follow-up: key the registry/lookup by logical identity
  or reject canonical-key collisions at promotion. No broader guarantee is
  claimed here.
- Intentional unfiltered-scope syntax exceptions (not deferred fixes): the path
  walk and `OptionScopeAuthority` match owned options through `AllOptions`
  (`ArgumentParser.cs:41-47`, `OptionScopeAuthority.cs:11-22`) and enforce
  final-target bindability at the guard; combined-short cluster expansion uses
  `TargetCommand.AllOptions` (`ArgumentParser.cs:399-406`) to preserve
  `ClusterPathWalkTests` path-walk/surplus behavior, then enforces bindability
  through the post-route guard (`ArgumentParser.cs:462,650-679`). The
  post-route option list is `BindableOptions` (`ArgumentParser.cs:230`); only
  that cluster branch reads `AllOptions` after routing.

## Read-through

- ADR-0004b (`0004b-global-option-identity.md:21-22,44-46`) canonical-key
  identity/merge is historical and reads through this record. The
  `OwnerCommand`/`BindTarget` split and promotion signature gate stand. Its
  `AllOptions` ref-dedup view remains for unfiltered scope composition; target
  option consumers use `BindableOptions`.
- ADR-0005b (`0005b-satisfied-required-bare-repeat.md:13`) cites the canonical
  key as the bare-ledger key; that key is now logical (`ParseResult.cs:18,55-56`).
  The satisfied-required bare-repeat policy stands unchanged.
- ADR-0024 (`0024-option-parser-defaults.md:8`) preserving ADR-0004b's
  `OwnerCommand`/`BindTarget` identity policy reads through this record for the
  logical identity key only.

## Docs and tests

- Current behavior lives in `docs/advanced.md#sub-commands`,
  `docs/commands.md#option-settings`, `docs/commands.md#inherited-options`,
  `docs/commands.md#required-means-present-not-non-empty`,
  `docs/commands.md#how-typing-works`, `docs/advanced.md#global-options`, and
  `CONTEXT.md` ("Pre-child option", "Bindable option"), then this ADR.
- Docs same pass: `docs/advanced.md` (sub-commands, global options, root
  shadow/bindability), `docs/commands.md` (grouping parent, option settings,
  inherited options, required, repeats, root rules), `CONTEXT.md` (Pre-child
  option, Bindable option), `docs/adr/README.md` index row, ADR-0004b pointer
  note, and `CHANGELOG.md` (`Unreleased` / Fixed).
