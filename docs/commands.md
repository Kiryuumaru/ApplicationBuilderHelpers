# Commands

Commands are classes. Options are named flags. Arguments are positional words. Subcommands are space-separated names.

## Define a Command

```csharp
using ApplicationBuilderHelpers;
using ApplicationBuilderHelpers.Attributes;
using Microsoft.Extensions.Hosting;

[Command("build", description: "Build the project")]
public class BuildCommand : Command
{
    protected override ValueTask Run(
        ApplicationHost<HostApplicationBuilder> applicationHost,
        CancellationToken cancellationToken)
    {
        // Return normally for success (exit 0) when no external cancellation is live.
        return ValueTask.CompletedTask;
    }
}
```

Extend `Command`. Override `Run`. Mark the class with `[Command]`.

### Naming Commands

```csharp
[Command(description: "Description only")]          // Runs at the root, no name
[Command(name: "name")]                               // Named command
[Command("name", description: "With description")]    // Named with help text
```

A single positional string is the description-only unnamed-root form; use `name:` or the two-argument form to name a command.

Use spaces for subcommands:

```csharp
[Command("deploy prod", description: "Deploy to production")]
```

Rules for names:

| Name | Result |
|---|---|
| No name (description only) | Runs at the root |
| `""` or only spaces | Build error, exit `1`: name must not be empty |
| Name starting with `-` | Build error, exit `1`: names must not start with `-` |
| Extra spaces (`"a  b"`) | Treated as single spaces |

A root with no command behind it needs a subcommand: running it bare exits `2`. A root with its own run plus subcommands reports a bare non-child first word as `No command found` (`UnknownCommand`, exit `2`), with a pointer only when close. See [Advanced Topics](advanced.md).

Grouping parents without their own `Run` still render a synthetic help page: `myapp deploy --help` lists child commands under `COMMANDS:` and appends `<COMMAND> [ARGS...]` to usage. When the parser is on a grouping parent, an exact `--version`/`-V` token that co-occurs with a live help token before `--` is skipped during help-target resolution. It does not change that help target or the typo result: `myapp deploy --help --version` shows the same help, and `myapp deploy sett --help` and `myapp deploy --version sett --help` report the same error. This covers only those reserved tokens; any other dash-led option remains grammar-dependent. On a grouping parent, a version-only request still wins even with a bare surplus (`myapp deploy --version bogus` prints the version, exit `0`). See [Exit Contract](#exit-contract). An option typed before the child name passes to the final command only when it is logically identical to a bindable option there: a promoted global (identical signature on all non-root concrete commands), the same inherited/shared property declaration, or the same option definition. Otherwise it fails as `Unknown option: --name` (exit `2`). When an ancestor consumed the option, the footer points at the final command, even when it declares a distinct option with the same name; separate local `--config` declarations make `myapp --config v test` fail as `Unknown option: --config`. Promoted globals pass before or after the child name to a leaf that binds them; a concrete root follows the shadow and bindability rules in [Global Options](advanced.md#global-options). Type the leaf name first for leaf options: `myapp deploy prod --force` runs the leaf.

### Command Base Classes

| Base class | Use for |
|---|---|
| `Command` | Console apps and workers (default) |
| `Command<THostApplicationBuilder>` | Web apps or custom hosts |

## Options

Add a property with `[CommandOption]`:

```csharp
[CommandOption('v', "verbose", Description = "Enable verbose output")]
public bool Verbose { get; set; }

[CommandOption('c', "config", Description = "Config file path", EnvironmentVariable = "APP_CONFIG")]
public string? ConfigPath { get; set; }

[CommandOption("timeout", Description = "Timeout in seconds")]
public int Timeout { get; set; } = 30;
```

Three forms:

```csharp
[CommandOption('s', "long-name")]   // Short and long: -s, --long-name
[CommandOption('s')]                 // Short only: -s
[CommandOption("long-name")]         // Long only: --long-name
```

A single-letter long name also answers its single-dash alias: `[CommandOption("a")]` binds both `-a` and `--a`. An explicit short wins.

### Option Settings

| Setting | What it does |
|---|---|
| `Description` | Help text |
| `EnvironmentVariable` | Env var used when a valued option is omitted (flags never consult env; blank counts as omitted) |
| `Required` | Fail with exit `2` when omitted (`""` counts as supplied) |
| `FromAmong` | Only accept these values (scalar enums fill this in automatically) |
| `CaseSensitive` | Match `FromAmong` values with exact case; does NOT affect option NAME matching (names always match exactly) |
| `Secret` | Never print the value; optional-option help always shows `Default: [REDACTED]` to signal secrecy, not that a default exists. The allowed-values list still shows — `[REDACTED]` may be one of the listed values |

Do not declare your own `-h` or `-V`. They belong to `--help` and `--version` and fail the build. `-?` and `/?` are also reserved as bare-token help aliases on every OS; quote them on Unix shells (`'-?'`, `'/?'`) so the shell does not glob them.

Two distinct logical options bindable to one command must not share a short flag. Short-name validation checks the command's bindable options and groups them by logical identity: a root-local option and a separate promoted leaf copy may reuse the same short, while distinct logical options bindable to the same command fail the build. If a shared base class declares `-l, --log-level` on all non-root concrete commands, it becomes one shared global. Leaf commands must then avoid reusing `-l`; use a long-only flag like `--local` instead.

Promotion also requires value-equal initializer values captured at registration/build time across the non-root concrete commands. Arrays and materialized `List<T>` match element-wise in order; lazy, custom, or unordered collections stay command-local. Only a promoted global, an option from the same inherited/shared property declaration, or the same option definition is logically identical. Non-promoted local declarations with the same name stay separate: they never merge, satisfy each other's `Required`, cross-count strict-mode duplicates, or share collections, defaults, or environment fallbacks. A pre-child option passes only when logically identical to a bindable final-command option; otherwise it fails as `Unknown option: --name` (exit `2`) with the final command's footer, before duplicate, required, conversion, or validation checks. Trailing `--help`/`--version` does not forgive it. See [Global Options](advanced.md#global-options).

Promotion scans the non-root concrete commands; the concrete root is handled separately. A root declaration with a matching signature joins the promoted group and binds at the root. A divergent root-local declaration with the same spelling stays root-local and shadows the promoted global at the root; root help shows the root-local option once, and a promoted-only alias the root-local option does not declare fails as `Unknown option` (exit `2`) at the root. With no root declaration, the leaf-owned promoted copy is not bindable on the concrete root target: the concrete root's help and completion omit it, bare root execution does not apply its `Required`, environment, or default, and root-only use of that spelling fails as `Unknown option: --name` (exit `2`) with the root/global footer. Leaves still bind their own declaration, including its `Required`, environment, and default rules. Option resolution, validation, required checks, environment/default fallbacks, duplicate checks, binding, help, and completion use only options whose `[CommandOption]` property declaration can bind to the target command; combined-short cluster syntax expands against the full scope, but a resolved non-bindable member fails as `Unknown option: -<short>` (exit `2`) before validation or binding (it cannot consume a following child/value token or be silently dropped), and cluster ambiguity counts only known bindable shorts at the target; built-in `--help` stays visible.

### Env Var Fallback

When you set `EnvironmentVariable` and the user omits a valued option, the env value fills the option. A typed valued option always beats env. Flags never consult env. Empty or whitespace-only env counts as unset. Env rescues omitted valued options only.

### Omitted Values and Parser Defaults

An omitted optional valued option resolves its value in this order:

1. An explicit CLI value, including `""`.
2. A non-blank `EnvironmentVariable` fallback.
3. A non-CLR-default property initializer.
4. The registered parser default for the property's exact type, when runtime-assignable and allowed by `FromAmong`.
5. The CLR default.

Required options, flags, and collections never receive parser defaults. A required option still fails as missing when no explicit or env value exists. A flag keeps its bare or initializer value. A collection is not filled from a parser default.

On a non-nullable value type, an initializer that writes the CLR default (`= 0`, `= false`, a zero-valued enum such as `MyEnum.None`, or a zero-valued struct such as `new MyStruct(0)`) is indistinguishable from no initializer, so the parser default applies. On a nullable value type (`int?`, `bool?`), only `= null` is indistinguishable; `= 0` and `= false` are real initializers and win. On a reference type, only `= null` is indistinguishable; any non-null initializer wins. `= ""` is a real initializer even though help prints no `Default:` line for it.

An explicit or environment value that fails validation still fails with exit `2`; the parser default never rescues bad input. A parser default that is not runtime-assignable to the property type is ignored first: no binding, no parser `Default:` line, no error. `FromAmong` is checked only after that type gate; a default outside the list is likewise ignored, and the property keeps its initializer or CLR default.

A secret optional binds its parser default like any other option; help still shows `Default: [REDACTED]`. See [Custom Type Parsers](custom-type-parsers.md#defaults-for-omitted-options) for the `GetDefaultValue` contract and help formatting.

### Shared Instances and Help

`AddCommand<T>()` creates a fresh command per run. Help uses that run instance's initializer or parser default, and binding applies the same default.

`AddCommand(instance)` keeps one instance across runs. Help uses the registration-time initializer for a property that has one, even after an explicit value changes the live instance; binding still keeps that explicit value for later runs, so help and runtime can disagree on that property. For a property with no initializer or a CLR-default initializer, help uses the live value once an explicit CLI or environment value binds it, or once code changes it away from the registration snapshot. It uses the parser default while the property is untouched and still equals its registration snapshot. Binding applies the parser default only under the same conditions, so explicit state survives later omitted runs. An explicit CLI or environment value is recorded for the registration's lifetime: later omitted runs keep it, and help shows that live value even when it equals the CLR default (for example `--port=0`). After an explicit bind, resetting the property in code to its registration snapshot does not re-enable the parser default.

A fully private base option is fail-closed: no holder property resolves, so parser defaults never apply. Help may show a real initializer, but it does not follow a later explicit binding.

### Inherited Options

Parser defaults reach inherited options that are not fully private (for example public, protected, or internal), for both registration kinds. A real override resolves to the override property. An attribute-less shadow does not replace the inherited option. An independent `new` declaration with its own `[CommandOption]` also leaves the inherited option intact and stays a separate option. Options that share one inherited property declaration are the same logical option across commands, even when not promoted as a global; a pre-child occurrence passes to any command that shares that declaration. An independent `new` declaration stays a separate logical option. Any fully private base property (with or without a derived shadow) receives no parser default; a real initializer is preserved and shown in help.

### Required Means Present, Not Non-Empty

`Required` checks presence only. Typing `--name ""` or `""` supplies a value, so it passes `Required` and binds as `""`. Only omission fails `Required` with exit `2`. To reject empty text, guard it in code:

```csharp
using ApplicationBuilderHelpers.Exceptions;

if (string.IsNullOrEmpty(Name))
    throw new CommandException("Name must not be empty.", exitCode: 2);
```

Omitted means no value exists (env blank or missing counts as omitted). Empty means a zero-length value was supplied. A distinct local option with the same name on another command never satisfies `Required`; only a logically identical bindable option counts (see [Global Options](advanced.md#global-options)).

### Allowed Values

```csharp
[CommandOption('l', "level", FromAmong = new[] { "debug", "info", "warn", "error" })]
public string Level { get; set; } = "info";
```

Values compare after converting the typed text to your property type. So `02` matches `2` for an `int` option (`--level=02`). Bad values exit `2` with `Must be one of: ...`. See [Custom Type Parsers](custom-type-parsers.md).

### How Typing Works

- Bare `--verbose` means `true`. Bare `--no-verbose` means `false`.
- `--verbose=<literal>` binds the literal. Literals match case-insensitively: `true`/`false`/`yes`/`no`/`on`/`off`/`1`/`0`. An invalid literal fails as `InvalidValue` (exit `2`). Empty `--verbose=` fails the same way.
- `--verbose <literal>` binds only a valid boolean literal. A non-literal next word stays positional: `--verbose Alice` binds `true` and leaves `Alice` positional.
- `-v=true` and `-v true` bind like the long forms. Attached `-vtrue` never binds as a boolean; it follows the cluster path.
- An optional valued option never steals a flag-looking word. It fails as missing (exit `2`). A trailing bare repeat of a valued scalar fails the same way, even with env set or a prior value. Env covers omitted valued options only. Flags are bare-only and never consult env.
- A required valued option on a command with its own run takes the next word as its value even when it looks like a flag (`--name --force` binds `--force`), including a bare help or version token (`--name --help` binds `--help`). It never takes the `--` separator: `--name --` still fails as missing (exit `2`). A consumed help token is not a live request; without a separate version request it is data. A string-valued required option runs with that value; a typed required option still validates and converts the value, so it may exit `2` with `Invalid value ...` instead of running. A separate live `--version`/`-V` request before `--` still wins over the consumed token and prints the version instead.
- `--no-<name>` works only on `bool` flags and means `false`. Negation stays bare-only. `--no-<name>=<anything>` fails (exit `2`). `--no-<name>` followed by a boolean word fails the same way.
- Words after the first bare `--` are always positional. `--` itself is swallowed.
- Negative numbers (`-5`) count as positional. Reach a digit short with `-1=value` or after `--`.
- Grouped shorts (`-abc`) expand left to right against the full syntax scope. A valued short followed by exactly one known bindable short at the target command fails as ambiguous (exit `2`); a non-bindable short is treated as part of the attached value, so a root-valued `-x` plus a leaf-only non-bindable `-g` makes root `-xg` bind `x="g"`. Use `-n value`, `-n=value`, or place it last. Any other trailing characters glue as its value (`-nAlice` binds `n="Alice"`). A cluster-resolved member that is not logically identical and bindable to the target fails as `Unknown option: -<short>` (exit `2`) before validation, binding, environment/default fallback, or execution; it cannot consume a following child/value token or be silently dropped. A pre-child surplus word that already fails argument processing keeps its surplus error. `-h` and `-V` win mid-group. `-?` and `/?` never expand: `-?` is a bare help token and `-v?` reports `Unknown option: -?`. `-help` and `-version` never expand either (exact tokens only): each reports `Unknown option` with a did-you-mean pointer.
- A short that needs a value takes `-n value`, `-n=value`, or `-nvalue`; placed last, it binds the next word (`-ln Alice`).
- An empty `=`-form on a non-string option fails as `InvalidValue` (exit `2`); string options still bind empty.
- Unknown options report the name only, never the value: `Unknown option: --pasword`.
- Repeats: flags stay put; repeats of a valued scalar take the last value. Turn on strict mode with `SetRejectDuplicateOptions(true)` and a repeated scalar valued option fails as `DuplicateOption` (exit 2). Repeats count per bindable logical option: distinct local declarations with the same name never cross-count. Collections gather every value per bindable logical option and stay exempt, as do flags and environment-supplied values.
- `Required` options show `(required)` in help after the description.
- `@file` expands before parsing. File words splice in place.
- Words after the first bare `--` never expand. They stay literal, even `@@x`.
- `@@x` means literal `@x` before `--`. Lone `@` fails (exit `1`).
- An `@` inside a word never expands. `user@example.com` stays literal.

## Response Files (`@file`)

Put common words in a file. Reference it with `@path`. The library splices file words in place before parsing.

```sh
myapp @args.rsp
myapp deploy @prod.rsp --dry-run
```

`args.rsp` holds plain words:

```text
--verbose --data hello
```

Quote values with spaces. Use `"` or `'`. Newlines count as spaces. Files have no comments. An unterminated quote runs to end of file and is accepted as-is.

```text
--data "hello world"
--verbose
```

Rules:

- Expansion runs before completion, help, and parsing. Help from a file renders help (exit `0`). An expansion fault still fails (exit `1`).
- A `@file` token expands wherever it appears before `--`. After `--` it stays literal.
- `@@x` means literal `@x`. This works on the command line and inside files.
- Lone `@` names no file. It fails (exit `1`).
- Relative paths resolve against the current directory. Absolute paths work from any directory.
- Files can reference files. Reuse of one file twice succeeds. A cycle fails.
- Completion on a partial `@word` returns nothing (exit `0`). Other probes expand first, then complete.

Limits:

| Limit | Value |
|---|---|
| Max file size | 1 MB (1048576 bytes) per file |
| Max total read | 4 MB (4194304 bytes) |
| Max expanded args | 10000 args |
| Max nesting depth | 8 levels |

Errors exit `1` as `Fault` with a help-only footer. The message names the cause:

| Cause | Message contains |
|---|---|
| Lone `@` | `names no file` |
| Missing file | `not found` |
| Unreadable path | `is unreadable` |
| File over 1 MB | `exceeds size limit` |
| Total over 4 MB | `total size limit` |
| Over 10000 args | `exceeds 10000 arguments` |
| Over depth 8 | `exceeds nesting depth 8` |
| Cycle | `forms a cycle` |

The 10000-arg limit applies to the final expanded argv, including words typed on the command line. A bare `--` on the command line stops expansion after it; a `--` inside a file is an ordinary word and does not stop expansion.

This is argv only. It never reads app settings. For settings reuse, see `@ref:` in [Configuration](configuration.md).

## Arguments

Add a property with `[CommandArgument]`:

```csharp
[CommandArgument(Name = "source", Position = 0, Description = "Source file", Required = true)]
public string SourceFile { get; set; } = "";

[CommandArgument(Name = "dest", Position = 1, Description = "Destination")]
public string? DestPath { get; set; }
```

| Setting | What it does |
|---|---|
| `Name` | Display name in help |
| `Position` | Which positional word (starts at `0`) |
| `Description` | Help text |
| `Required` | Fail with exit `2` when omitted (`""` counts as supplied) |
| `FromAmong` | Only accept these values |
| `CaseSensitive` | Match values with exact case; does NOT affect argument NAME matching |
| `Secret` | Never print the value |

Typing `""` counts as supplied and binds as `""` for text. It satisfies `Required`; only omission fails `Required`. Check with `string.IsNullOrEmpty`, not `== null`. Need non-empty text? Guard it in code (see Options above).

Arguments belong to one command only. A root positional stays hidden from subcommands. It binds a bare word only when the root has no children; with children any bare non-child word fails as `No command found` (exit `2`). A surplus word on a leaf fails with `Unexpected argument` (exit `2`).

## Get Services in a Command

Define these markers once in your app. The library ships no service attributes, so bare `[FromServices]` does not compile alone. The gate matches by simple name (`FromServicesAttribute` / `FromKeyedServicesAttribute`) in any namespace:

```csharp
using System;

namespace MyApp;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public sealed class FromServicesAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public sealed class FromKeyedServicesAttribute(object key) : Attribute
{
    public object Key { get; } = key;
}
```

Do not use the built-in `Microsoft.Extensions.DependencyInjection.FromKeyedServicesAttribute` on properties. It targets parameters only and never compiles there. Use the shim above instead.

Mark a property with your `[FromServices]` shim and the library fills it before `Run`:

```csharp
using MyApp;

public class BuildCommand : Command
{
    [FromServices]
    public IMyService Service { get; set; } = null!;

    [FromKeyedServices("primary")]
    public ICache Cache { get; set; } = null!;

    protected override ValueTask Run(
        ApplicationHost<HostApplicationBuilder> applicationHost,
        CancellationToken cancellationToken)
    {
        // Service and Cache are already filled from the per-run scope.
        return ValueTask.CompletedTask;
    }
}
```

Pass the key as the constructor argument. The key is an `object` and the `Key` property carries it. The gate also reads a `Key = ...` named argument from shims shaped that way.

Rules:

- Keep input and services apart. A property with both `[CommandOption]` and `[FromServices]` always fails the build (exit `1`).
- Hiding with `new` never excuses a clash. Both copies are checked.
- Services resolve per run. Help, version, and validation paths create no scope.
- A missing service fails with exit `1`, never exit `2`.

## Run Cleanup Code

Ask for `LifetimeService` in your command with your `[FromServices]` shim (`using MyApp;`), then register callbacks:

```csharp
using MyApp;

[FromServices]
public LifetimeService Lifetime { get; set; } = null!;

// When the app starts stopping:
Lifetime.ApplicationExitingCallback(() => Console.WriteLine("stopping"));
// After shutdown completes:
Lifetime.ApplicationExitedCallback(() => Console.WriteLine("stopped"));
```

`Exiting` runs when the command or host stops. `Exited` runs after shutdown. Each phase runs once even when shutdown is signaled twice. On failure only `Exited` runs.

External cancellation maps to exit `130`. A signal or canceled outer token that arrives after `Run` returns normally and before the `Exiting` or `Exited` callbacks complete is recorded: the callbacks still run to completion, then `RunAsync` returns `130`.

## Register Commands

```csharp
// Fresh instance every run (usual case):
ApplicationBuilder.Create().AddCommand<MyCommand>();

// One shared instance (state carries between runs):
ApplicationBuilder.Create().AddCommand(new MyCommand());
```

Commands added between runs appear on the next run.

## Shell Completion

The library answers shell TAB probes before help and parsing. A command named `complete` never runs.

| Typed words | What happens |
|---|---|
| `complete --position N "<line>"` | Prints one candidate per line to stdout, exits `0`. Bare `complete` lists subcommands. |
| `completions script <bash\|zsh\|pwsh\|powershell\|fish>` | Prints a TAB shim for that shell. |
| `completions install [--shell <...>] [--dry-run]` | Writes the shim into your shell file. `--dry-run` prints `would-write: <path>` and changes nothing. |
| `completions uninstall [--shell <...>]` | Removes the shim. |

### Exit Contract

| Outcome | Exit code | Stream |
|---|---|---|
| `Run` returns normally (without a live external cancellation; also `--help` / `--version`) | `0` | stdout |
| Completion candidates and shims | `0` | stdout |
| Usage error (`UnknownOption`, `MissingRequired`, `RequiresSubcommand`, `InvalidValue`, `UnknownCommand`; `DuplicateOption` only with `SetRejectDuplicateOptions(true)` — repeats otherwise take the last value) | `2` | stderr |
| Unexpected fault (`Fault`, `NoImplementation`) or `Run` throwing `CommandException` | `1`, or `ex.ExitCode` | stderr |
| External cancellation (outer `CancellationToken` / Ctrl+C / SIGTERM), including during post-success lifetime cleanup | `130` | none (shutdown diagnostics use stderr by default in plain `Command` apps) |
| Host lifetime diagnostics | — | stderr or suppressed by default (plain `Command` apps) |

**Cancellation precedence.** External cancellation wins whenever it is live as the command returns or the host exits `0`: a pre-canceled outer token, Ctrl+C, or SIGTERM makes a command that returns normally exit `130`. Without an external cancellation request, an `OperationCanceledException` or internal cancellation exits `0`. Help, version, and completion answers stay `0`.

By default, host lifetime messages never reach stdout in plain `Command` apps. They write to stderr or stay silent; custom `Command<T>` hosts keep the console logger's stdout routing (see [Custom Host Types](advanced.md#custom-host-types)).

Duplicate errors list first, then missing, then invalid-value errors. An explicit bare valued option left with no value fails as missing even with env set. Env rescues only omitted valued options; flags never consult env. Error footers pair a route-relative `--help` hint with a global `--version` hint. A concrete root with its own run reports a leading bare non-child word as `UnknownCommand` before the `RequiresSubcommand` guard; a miss behind leading help tokens reports `No command found` before forwarding and only hits forward to target help. A named grouping parent reports a near miss behind its help token as `Unknown subcommand` with a pointer, while a far miss keeps the subcommand list. When an exact `--version`/`-V` token co-occurs with the help token before `--` on a grouping node, it is skipped during that routing: the same near-miss, far-miss, and surplus classification applies with the reserved token before or after help (`config --help --version bogus` exits `2` like `config --help bogus`; `config --version sett --help` matches `config sett --help`). A version token before the leaf path does not turn a leaf positional into surplus (`config --version get mykey --help` matches `config get mykey --help`). A dangling leaf option beside help still exits `2` when no version token is involved; when a version token before the leaf path is skipped, the leaf help is shown instead (`config get --format --help` exits `2`; `config --version get --format --help` shows the same stdout as `config get --help`). A required valued option on a command with its own run consumes a following help token as its value; a separate live version request wins over that consumed token. Only those reserved tokens are transparent; non-reserved dash-led options remain grammar-dependent. A version-only `config --version bogus` still prints the version (exit `0`). Full table lives in [API Reference](api-reference.md). Full help rules live in [Advanced Topics](advanced.md).

Bad shell names and install errors exit `2` on stderr. File errors exit `1` on stderr. Bare `completions` falls through to normal parsing.

## Exit Codes

`0` means success, `2` means bad input, `1` means failure, `130` means the run was canceled externally. Success answers use stdout. Errors use stderr. Full table lives in [API Reference](api-reference.md). Commands run the 8 shared setup steps in [Application Dependencies](application-dependencies.md).
