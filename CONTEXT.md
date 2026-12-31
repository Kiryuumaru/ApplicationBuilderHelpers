# ApplicationBuilderHelpers — Library User Glossary

Words this library uses in help, errors, and guides. Each entry says what you see as an app builder and where to learn more.

## Settings that reuse another key (`@ref:`)

Use `@ref:OtherKey` when one setting should copy another. See [Configuration](docs/configuration.md).

- **Reference**: A setting whose value is `@ref:SomeKey`. It copies `SomeKey`.
- **Chain**: A reference that points to another reference, followed until a plain value is found.
- **Hop**: One `@ref:` resolution from a reference to the key it points at.
- **Final value**: The plain value at the end of the chain.
- **Circular reference**: A chain that loops back on itself. It fails to resolve.
- **Too-deep chain**: A chain that would need more than 32 `@ref:` hops. It fails to resolve.
- **Missing or empty key**: A chain that hits a missing or empty setting. It fails to resolve.
- **Case-insensitive**: Key matching ignores case while following a chain.

## Command-line input

See [Commands](docs/commands.md).

- **Supplied**: You typed the option, even as `""`. A non-blank env fallback also counts for valued options; flags never consult env.
- **Missing**: You typed nothing and no usable fallback exists for a valued option. Required inputs then fail with exit `2`. Flags never consult env, so an omitted required flag is always missing.
- **Blank env**: An empty or whitespace-only env fallback counts as unset, never as supplied.
- **Empty string**: Typing `""` counts as supplied, so it satisfies `Required`. Only an omitted value fails `Required`. It binds as `""` for text. Named `bool` flags reject it. Other types follow their own parser. Need non-empty text? Guard it yourself with `string.IsNullOrEmpty`.
- **Boolean flag value**: A `bool`/`bool?` option binds bare (`--verbose` is `true`, `--no-verbose` is `false`), in-token (`--verbose=off`), or beside a valid boolean literal (`--verbose off`). Literals match `true`/`false`/`yes`/`no`/`on`/`off`/`1`/`0` case-insensitively. An invalid or empty `=`-literal fails (exit `2`). A non-literal next word stays positional. Negation stays bare-only.
- **Omitted**: You supplied no CLI value. A non-blank env fallback may still fill a valued option; otherwise an optional valued option uses a non-CLR-default initializer, else its registered parser default, else its CLR default. Required inputs fail; flags and collections never take parser defaults.
- **Parser default**: The value `ICommandTypeParser.GetDefaultValue()` returns for a type. An omitted optional valued option can bind it when it is runtime-assignable to the property type, `FromAmong` allows it, and the property has no initializer or the initializer writes the CLR default. See [Custom Type Parsers](docs/custom-type-parsers.md#defaults-for-omitted-options).
- **Trailing bare repeat**: A value-taking option typed with no usable next word (for example `--tag` after `--tag=a`). Required inputs fail. Optional inputs keep the earlier value, or fail when no earlier value exists.
- **Help**: `--help`, `-h`, `-?`, or `/?` before `--` usually shows help with exit `0`. Bad values still fail with exit `2`. On a concrete root (own run plus children) only a hit behind leading help forwards to target help: any miss reports `No command found` first. On a named grouping parent a near miss behind its help token reports `Unknown subcommand` with a pointer, while a far miss keeps the subcommand list. On a grouping node, an exact `--version`/`-V` token that co-occurs with a help token before `--` is skipped while resolving the help target, in either order; this covers only those reserved tokens, and other dash-led options remain grammar-dependent. A version token before a leaf path also does not turn that leaf's positionals into surplus (`config --version get mykey --help` matches `config get mykey --help`). On a leaf, a dangling valued option beside help still exits `2` when no version token is involved (`config get --format --help`); when a version token before the leaf path is skipped, the leaf help wins (`config --version get --format --help` shows `config get` help). A version-only `config --version bogus` still prints the version (exit `0`). On Unix shells quote the `?` aliases (`'-?'`, `'/?'`) so the shell does not glob them.
- **Consumed help token**: A bare help token consumed as a required option's value on a command with its own run. It is not a live help request; without a separate version request it is data. A string-valued required option runs with that token as its value; a typed required option still validates and converts it and may exit `2` with `Invalid value ...` instead of running. A separate live `--version`/`-V` request before `--` wins over the consumed token and prints the version instead.
- **Command-name text**: The name in `[Command(name: "deploy prod")]`. Groups separated by spaces become subcommands. A root positional binds a bare word only when the root has no children; with children any bare non-child word fails as `No command found` (exit `2`).
- **Pre-child option**: An option typed before a child command name. It passes to the final command only when logically identical to a bindable option there: a promoted global (identical signature on all non-root concrete commands), the same inherited/shared property declaration, or the same option definition. Otherwise it fails as `Unknown option: --name` (exit `2`); when an ancestor consumed it, the footer is scoped to the final command, even when that command declares a distinct option with the same name. Non-promoted local declarations with the same name stay separate: they never merge, satisfy each other's `Required`, cross-count duplicates, or share collections, defaults, or environment fallbacks. See [Commands](docs/commands.md) and [Advanced Topics](docs/advanced.md#global-options).
- **Bindable option**: An option whose `[CommandOption]` property declaration can bind to the target command's type; built-in `--help` stays visible. Resolution, validation, required checks, environment/default fallbacks, duplicate checks, binding, help, and completion use only bindable options for that target. Combined-short cluster syntax expands against the full scope, but a resolved member not bindable to the target fails as `Unknown option: -<short>` (exit `2`) before validation/binding; it cannot consume a following child/value token or be silently dropped, and cluster ambiguity counts only known bindable shorts at the target (a non-bindable short is attached value). At a concrete root, a leaf-owned promoted global is not bindable: a matching root declaration joins the promoted group, a divergent root-local option shadows the same-spelling promoted global, the concrete root's help and completion omit leaf-owned copies, and root-only use of a leaf-only alias fails as `Unknown option: --name` (exit `2`). See [Commands](docs/commands.md) and [Advanced Topics](docs/advanced.md#global-options).
- **Response file**: A text file of command-line words, referenced as `@path`. Words splice in before parsing.
- **Expansion fault**: A bad `@file` reference (missing, unreadable, over limits, cycle, lone `@`). It exits `1`.
- **Escaped `@`**: `@@x` means literal `@x`. An `@` inside a word stays literal.

## Services in commands

See [Commands](docs/commands.md).

- **Asking for a service**: Adding your `[FromServices]` shim so the library fills the property for you. Define the shims once; the gate matches by simple name in any namespace.
- **Asking for a keyed service**: Adding your property-capable `FromKeyedServicesAttribute` shim with its `object` key (`[FromKeyedServices("primary")]` or `Key = ...`). The built-in keyed marker targets parameters only and cannot sit on properties.
- **Marking for both input and service**: Putting a command-line marker (`[CommandOption]` or `[CommandArgument]`) and a service marker on the same property. This is always a build error with exit `1`.
- **Hiding with `new`**: A derived property that hides a base property. Both copies are still checked, so a clash on either one still errors.

## Reserved short flags

`h` and `V` belong to `--help` and `--version`. Do not declare your own `-h` or `-V`. See [Commands](docs/commands.md).

## Exit codes

`0` means success (without a live external cancellation), help, version, or completion. `2` means bad input. `1` means failure. `130` means canceled (outer cancel, Ctrl+C, or SIGTERM). See [Commands](docs/commands.md).
