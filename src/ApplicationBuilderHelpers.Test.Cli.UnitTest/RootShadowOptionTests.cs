using ApplicationBuilderHelpers.Attributes;
using ApplicationBuilderHelpers.Extensions;
using Microsoft.Extensions.Hosting;

namespace ApplicationBuilderHelpers.Test.Cli.UnitTest;

/// <summary>
/// In-process root-local shadow and promoted-global binding guards.
/// A concrete root option that diverges from a promoted leaf option stays
/// root-local: root runs and root help see only the bindable root declaration,
/// while leaves keep their own promoted declaration. Non-bindable promoted
/// copies are excluded from root validation, binding, help, completion, and
/// duplicate-short scopes without turning into reflection faults, false
/// required errors, or hierarchy conflicts. Runs in the non-parallel
/// ConsoleDecoupling collection.
/// </summary>
[Collection("ConsoleDecoupling")]
public sealed class RootShadowOptionTests
{
    private const string ExecutableName = "root-shadow-test";
    private const string LeafModeEnvironment = "PARKER_ROOTSHADOW_LEAF_MODE";
    private const string ChildGlobalEnvironment = "PARKER_ROOTSHADOW_CHILD_GLOBAL";

    private static readonly SemaphoreSlim StateGate = new(1, 1);

    [Command(description: "Root with its own environment-free mode option.")]
    public sealed class ShadowRootModeCommand : Command
    {
        [CommandOption('m', "mode", Description = "Root mode.")]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"shadow root mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("envleaf alpha", "First leaf with a divergent promoted mode option.")]
    public sealed class ShadowEnvLeafAlphaCommand : Command
    {
        [CommandOption('m', "mode", Description = "Leaf mode.", EnvironmentVariable = LeafModeEnvironment)]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"envleaf alpha mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("envleaf beta", "Second leaf with a divergent promoted mode option.")]
    public sealed class ShadowEnvLeafBetaCommand : Command
    {
        [CommandOption('m', "mode", Description = "Leaf mode.", EnvironmentVariable = LeafModeEnvironment)]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"envleaf beta mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command(description: "Root with an optional divergent required-leaf option.")]
    public sealed class ShadowRequiredRootCommand : Command
    {
        [CommandOption("reqmode", Description = "Root reqmode.")]
        public string? ReqMode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"reqroot root reqmode={ReqMode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("reqleaf alpha", "First leaf with a required promoted option.")]
    public sealed class ShadowRequiredLeafAlphaCommand : Command
    {
        [CommandOption("reqmode", Description = "Leaf reqmode.", Required = true)]
        public string? ReqMode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"reqleaf alpha reqmode={ReqMode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("reqleaf beta", "Second leaf with a required promoted option.")]
    public sealed class ShadowRequiredLeafBetaCommand : Command
    {
        [CommandOption("reqmode", Description = "Leaf reqmode.", Required = true)]
        public string? ReqMode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"reqleaf beta reqmode={ReqMode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command(description: "Root with a long-only mode option.")]
    public sealed class LongOnlyRootCommand : Command
    {
        [CommandOption("mode", Description = "Root long mode.")]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"longroot root mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("longroot alpha", "First leaf with a short and long mode option.")]
    public sealed class LongOnlyLeafAlphaCommand : Command
    {
        [CommandOption('m', "mode", Description = "Leaf long mode.")]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"longroot alpha mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("longroot beta", "Second leaf with a short and long mode option.")]
    public sealed class LongOnlyLeafBetaCommand : Command
    {
        [CommandOption('m', "mode", Description = "Leaf long mode.")]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"longroot beta mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command(description: "Concrete root with no local options.")]
    public sealed class NoLocalRootCommand : Command
    {
        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine("rootnora root ran");
            return ValueTask.CompletedTask;
        }
    }

    [Command("childglobal alpha", "First leaf with a promoted environment-backed option.")]
    public sealed class ChildGlobalAlphaCommand : Command
    {
        [CommandOption('g', "globalenv", Description = "Child global.", EnvironmentVariable = ChildGlobalEnvironment)]
        public string? GlobalEnv { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"childglobal alpha globalenv={GlobalEnv ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("childglobal beta", "Second leaf with a promoted environment-backed option.")]
    public sealed class ChildGlobalBetaCommand : Command
    {
        [CommandOption('g', "globalenv", Description = "Child global.", EnvironmentVariable = ChildGlobalEnvironment)]
        public string? GlobalEnv { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"childglobal beta globalenv={GlobalEnv ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command(description: "Root with a same-short root-mode option.")]
    public sealed class SameShortRootCommand : Command
    {
        [CommandOption('m', "rootmode", Description = "Root mode.")]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"sameshort root mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("sameshort alpha", "First leaf with a same-short leaf-mode option.")]
    public sealed class SameShortAlphaCommand : Command
    {
        [CommandOption('m', "leafmode", Description = "Leaf mode.")]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"sameshort alpha mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("sameshort beta", "Second leaf with a same-short leaf-mode option.")]
    public sealed class SameShortBetaCommand : Command
    {
        [CommandOption('m', "leafmode", Description = "Leaf mode.")]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"sameshort beta mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command(description: "Concrete root with no local short options.")]
    public sealed class QuietRootCommand : Command
    {
        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine("quietroot root ran");
            return ValueTask.CompletedTask;
        }
    }

    [Command("quietleaf alpha", "First leaf with a promoted quiet flag.")]
    public sealed class QuietLeafAlphaCommand : Command
    {
        [CommandOption('q', "quiet", Description = "Quiet flag.")]
        public bool Quiet { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"quietleaf alpha quiet={Quiet}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("quietleaf beta", "Second leaf with a promoted quiet flag.")]
    public sealed class QuietLeafBetaCommand : Command
    {
        [CommandOption('q', "quiet", Description = "Quiet flag.")]
        public bool Quiet { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"quietleaf beta quiet={Quiet}");
            return ValueTask.CompletedTask;
        }
    }

    [Command(description: "Root with a verbosity flag and promoted leaf-valued siblings.")]
    public sealed class VerboseClusterRootCommand : Command
    {
        [CommandOption('v', "verbose", Description = "Verbose flag.")]
        public bool Verbose { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"vexroot verbose={Verbose}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("vexleaf alpha", "First leaf with a promoted global value option.")]
    public sealed class VerboseClusterLeafAlphaCommand : Command
    {
        [CommandOption('g', "globalenv", Description = "Global env value.")]
        public string? GlobalEnv { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"vexleaf alpha globalenv={GlobalEnv ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("vexleaf beta", "Second leaf with a promoted global value option.")]
    public sealed class VerboseClusterLeafBetaCommand : Command
    {
        [CommandOption('g', "globalenv", Description = "Global env value.")]
        public string? GlobalEnv { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"vexleaf beta globalenv={GlobalEnv ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command(description: "Root with valued x and flag y short options.")]
    public sealed class AmbiguityRootCommand : Command
    {
        [CommandOption('x', "xval", Description = "Root x value.")]
        public string? X { get; set; }

        [CommandOption('y', "yflag", Description = "Root y flag.")]
        public bool Y { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"ambroot x={X ?? "null"} y={Y}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("ambroot alpha", "First leaf with bindable x and g shorts.")]
    public sealed class AmbiguityLeafAlphaCommand : Command
    {
        [CommandOption('x', "xval", Description = "Leaf x value.")]
        public string? X { get; set; }

        [CommandOption('g', "gval", Description = "Leaf g value.")]
        public string? G { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"ambroot alpha x={X ?? "null"} g={G ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("ambroot beta", "Second leaf with bindable x and g shorts.")]
    public sealed class AmbiguityLeafBetaCommand : Command
    {
        [CommandOption('x', "xval", Description = "Leaf x value.")]
        public string? X { get; set; }

        [CommandOption('g', "gval", Description = "Leaf g value.")]
        public string? G { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"ambroot beta x={X ?? "null"} g={G ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Fact]
    public async Task RootDivergentEnv_BareRoot_WithLeafEnvironmentSet_ExitsClean()
    {
        var root = new ShadowRootModeCommand();
        var alpha = new ShadowEnvLeafAlphaCommand();
        var beta = new ShadowEnvLeafBetaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(beta);

        var (exitCode, output, error) = await RunCapturedAsync(
            builder,
            [],
            new Dictionary<string, string?> { [LeafModeEnvironment] = "ENV_LEAF_VALUE" });

        Assert.Equal(0, exitCode);
        Assert.Contains("shadow root mode=null", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(root.Mode);
        Assert.Null(alpha.Mode);
        Assert.Null(beta.Mode);
    }

    [Theory]
    [InlineData("--mode")]
    [InlineData("-m")]
    public async Task RootDivergentEnv_RootLocalInvocation_BindsRoot(string token)
    {
        var root = new ShadowRootModeCommand();
        var alpha = new ShadowEnvLeafAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new ShadowEnvLeafBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(
            builder,
            [token, "ROOT_VALUE"],
            new Dictionary<string, string?> { [LeafModeEnvironment] = "ENV_LEAF_VALUE" });

        Assert.Equal(0, exitCode);
        Assert.Contains("shadow root mode=ROOT_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Equal("ROOT_VALUE", root.Mode);
        Assert.Null(alpha.Mode);
    }

    [Fact]
    public async Task RootDivergentEnv_LeafWithoutCli_WithEnvironment_BindsLeaf()
    {
        var root = new ShadowRootModeCommand();
        var alpha = new ShadowEnvLeafAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new ShadowEnvLeafBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(
            builder,
            ["envleaf", "alpha"],
            new Dictionary<string, string?> { [LeafModeEnvironment] = "ENV_LEAF_VALUE" });

        Assert.Equal(0, exitCode);
        Assert.Contains("envleaf alpha mode=ENV_LEAF_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(root.Mode);
        Assert.Equal("ENV_LEAF_VALUE", alpha.Mode);
    }

    [Fact]
    public async Task RootDivergentEnv_LeafCli_BindsLeafOverEnvironment()
    {
        var root = new ShadowRootModeCommand();
        var alpha = new ShadowEnvLeafAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new ShadowEnvLeafBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(
            builder,
            ["envleaf", "alpha", "-m", "CLI_LEAF_VALUE"],
            new Dictionary<string, string?> { [LeafModeEnvironment] = "ENV_LEAF_VALUE" });

        Assert.Equal(0, exitCode);
        Assert.Contains("envleaf alpha mode=CLI_LEAF_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(root.Mode);
        Assert.Equal("CLI_LEAF_VALUE", alpha.Mode);
    }

    [Fact]
    public async Task RootDivergentEnv_Help_ShowsRootLocalOnce_LeafHelpShowsPromoted()
    {
        var rootHelpBuilder = CreateBuilder()
            .AddCommand(new ShadowRootModeCommand())
            .AddCommand(new ShadowEnvLeafAlphaCommand())
            .AddCommand(new ShadowEnvLeafBetaCommand());

        var (rootCode, rootOutput, rootError) = await RunCapturedAsync(rootHelpBuilder, ["--help"]);

        Assert.Equal(0, rootCode);
        Assert.True(string.IsNullOrWhiteSpace(rootError), $"Expected empty stderr but got: {rootError}");
        Assert.Contains("Root mode.", rootOutput);
        Assert.DoesNotContain("Leaf mode.", rootOutput);
        Assert.Contains("--mode", HelpSection(rootOutput, "OPTIONS:"));
        Assert.DoesNotContain("--mode", HelpSection(rootOutput, "GLOBAL OPTIONS:"));
        Assert.Equal(1, CountOccurrences(rootOutput, "--mode"));

        var leafHelpBuilder = CreateBuilder()
            .AddCommand(new ShadowRootModeCommand())
            .AddCommand(new ShadowEnvLeafAlphaCommand())
            .AddCommand(new ShadowEnvLeafBetaCommand());

        var (leafCode, leafOutput, leafError) = await RunCapturedAsync(leafHelpBuilder, ["envleaf", "alpha", "--help"]);

        Assert.Equal(0, leafCode);
        Assert.True(string.IsNullOrWhiteSpace(leafError), $"Expected empty stderr but got: {leafError}");
        Assert.Contains("--mode", HelpSection(leafOutput, "GLOBAL OPTIONS:"));
        Assert.Contains("Leaf mode.", leafOutput);
        Assert.DoesNotContain("Root mode.", leafOutput);
        Assert.Equal(1, CountOccurrences(leafOutput, "--mode"));
    }

    [Fact]
    public async Task PromotedRequiredLeafOption_BareRoot_DoesNotReportMissingRequired()
    {
        var root = new ShadowRequiredRootCommand();
        var alpha = new ShadowRequiredLeafAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new ShadowRequiredLeafBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, []);

        Assert.Equal(0, exitCode);
        Assert.Contains("reqroot root reqmode=null", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(root.ReqMode);
        Assert.Null(alpha.ReqMode);
    }

    [Fact]
    public async Task PromotedRequiredLeafOption_RootLocalInvocation_BindsRoot()
    {
        var root = new ShadowRequiredRootCommand();
        var alpha = new ShadowRequiredLeafAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new ShadowRequiredLeafBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["--reqmode", "ROOT_REQ"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("reqroot root reqmode=ROOT_REQ", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Equal("ROOT_REQ", root.ReqMode);
        Assert.Null(alpha.ReqMode);
    }

    [Fact]
    public async Task PromotedRequiredLeafOption_LeafWithoutValue_StillReportsMissingRequired()
    {
        var root = new ShadowRequiredRootCommand();
        var alpha = new ShadowRequiredLeafAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new ShadowRequiredLeafBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["reqleaf", "alpha"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Missing required option: --reqmode", error);
        Assert.DoesNotContain("Unknown option", error);
        Assert.Null(root.ReqMode);
        Assert.Null(alpha.ReqMode);
    }

    [Fact]
    public async Task PromotedRequiredLeafOption_LeafFirst_BindsLeaf()
    {
        var root = new ShadowRequiredRootCommand();
        var beta = new ShadowRequiredLeafBetaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(new ShadowRequiredLeafAlphaCommand()).AddCommand(beta);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["reqleaf", "beta", "--reqmode", "LEAF_REQ"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("reqleaf beta reqmode=LEAF_REQ", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(root.ReqMode);
        Assert.Equal("LEAF_REQ", beta.ReqMode);
    }

    [Theory]
    [InlineData("space", "-m", "ALIAS_VALUE")]
    [InlineData("equals", "-m", "ALIAS_VALUE")]
    [InlineData("attached", "-m", "ALIAS_VALUE")]
    public async Task RootLongOnly_GlobalShortAliasAtRoot_ReportsUnknownOption(string form, string expectedOption, string value)
    {
        var args = form switch
        {
            "space" => new[] { "-m", value },
            "equals" => new[] { $"-m={value}" },
            "attached" => new[] { $"-m{value}" },
            _ => throw new ArgumentOutOfRangeException(nameof(form)),
        };
        var root = new LongOnlyRootCommand();
        var alpha = new LongOnlyLeafAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new LongOnlyLeafBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, args);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains($"Unknown option: {expectedOption}", error);
        Assert.DoesNotContain(value, error);
        Assert.DoesNotContain("does not match target type", error);
        Assert.Null(root.Mode);
        Assert.Null(alpha.Mode);
    }

    [Fact]
    public async Task RootLongOnly_RootLocalLong_BindsRoot()
    {
        var root = new LongOnlyRootCommand();
        var alpha = new LongOnlyLeafAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new LongOnlyLeafBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["--mode", "ROOT_LONG"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("longroot root mode=ROOT_LONG", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Equal("ROOT_LONG", root.Mode);
        Assert.Null(alpha.Mode);
    }

    [Fact]
    public async Task RootLongOnly_LeafAlias_BindsLeaf()
    {
        var root = new LongOnlyRootCommand();
        var alpha = new LongOnlyLeafAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new LongOnlyLeafBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["longroot", "alpha", "-m", "LEAF_ALIAS"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("longroot alpha mode=LEAF_ALIAS", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(root.Mode);
        Assert.Equal("LEAF_ALIAS", alpha.Mode);
    }

    [Fact]
    public async Task RootLongOnly_DanglingPromotedShortAliasAtRoot_ReportsUnknownOption()
    {
        var root = new LongOnlyRootCommand();
        var alpha = new LongOnlyLeafAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new LongOnlyLeafBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["-m"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: -m", error);
        Assert.DoesNotContain("Missing value", error);
        Assert.DoesNotContain("does not match target type", error);
        Assert.Null(root.Mode);
        Assert.Null(alpha.Mode);
    }

    [Fact]
    public async Task RootLongOnly_DanglingRootLocalAtRoot_ReportsMissingValue()
    {
        var root = new LongOnlyRootCommand();
        var alpha = new LongOnlyLeafAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new LongOnlyLeafBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["--mode"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Missing value for option: --mode", error);
        Assert.DoesNotContain("Unknown option", error);
        Assert.Null(root.Mode);
        Assert.Null(alpha.Mode);
    }

    [Fact]
    public async Task RootWithoutLocalOption_ChildPromotedEnv_BareRoot_ExitsZero()
    {
        var alpha = new ChildGlobalAlphaCommand();
        var beta = new ChildGlobalBetaCommand();
        var builder = CreateBuilder()
            .AddCommand(new NoLocalRootCommand())
            .AddCommand(alpha)
            .AddCommand(beta);

        var (exitCode, output, error) = await RunCapturedAsync(
            builder,
            [],
            new Dictionary<string, string?> { [ChildGlobalEnvironment] = "CHILD_ENV_VALUE" });

        Assert.Equal(0, exitCode);
        Assert.Contains("rootnora root ran", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(alpha.GlobalEnv);
        Assert.Null(beta.GlobalEnv);
    }

    [Theory]
    [InlineData("--globalenv")]
    [InlineData("-g")]
    public async Task RootWithoutLocalOption_ExplicitRootGlobalAlias_ReportsUnknownOption(string token)
    {
        var alpha = new ChildGlobalAlphaCommand();
        var builder = CreateBuilder()
            .AddCommand(new NoLocalRootCommand())
            .AddCommand(alpha)
            .AddCommand(new ChildGlobalBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, [token, "ROOT_GLOBAL_VALUE"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains($"Unknown option: {token}", error);
        Assert.DoesNotContain("ROOT_GLOBAL_VALUE", error);
        Assert.DoesNotContain("does not match target type", error);
        Assert.Null(alpha.GlobalEnv);
    }

    [Theory]
    [InlineData("--globalenv")]
    [InlineData("-g")]
    public async Task RootWithoutLocalOption_DanglingChildGlobalAtRoot_ReportsUnknownOption(string token)
    {
        var alpha = new ChildGlobalAlphaCommand();
        var beta = new ChildGlobalBetaCommand();
        var builder = CreateBuilder()
            .AddCommand(new NoLocalRootCommand())
            .AddCommand(alpha)
            .AddCommand(beta);

        var (exitCode, output, error) = await RunCapturedAsync(builder, [token]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains($"Unknown option: {token}", error);
        Assert.DoesNotContain("Missing value", error);
        Assert.DoesNotContain("does not match target type", error);
        Assert.Null(alpha.GlobalEnv);
        Assert.Null(beta.GlobalEnv);
    }

    [Fact]
    public async Task RootWithoutLocalOption_ChildPromotedEnv_LeafBindsFromEnvironment()
    {
        var alpha = new ChildGlobalAlphaCommand();
        var beta = new ChildGlobalBetaCommand();
        var builder = CreateBuilder()
            .AddCommand(new NoLocalRootCommand())
            .AddCommand(alpha)
            .AddCommand(beta);

        var (exitCode, output, error) = await RunCapturedAsync(
            builder,
            ["childglobal", "alpha"],
            new Dictionary<string, string?> { [ChildGlobalEnvironment] = "CHILD_ENV_VALUE" });

        Assert.Equal(0, exitCode);
        Assert.Contains("childglobal alpha globalenv=CHILD_ENV_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Equal("CHILD_ENV_VALUE", alpha.GlobalEnv);
        Assert.Null(beta.GlobalEnv);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task RootWithoutLocalOption_ChildGlobalAtSyntheticGrouping_ReachesRequiresSubcommand(bool rootFirst)
    {
        var builder = CreateBuilder()
            .AddCommand(new NoLocalRootCommand())
            .AddCommand(new ChildGlobalAlphaCommand())
            .AddCommand(new ChildGlobalBetaCommand());
        var args = rootFirst
            ? new[] { "--globalenv", "GROUP_VALUE", "childglobal" }
            : new[] { "childglobal", "--globalenv", "GROUP_VALUE" };

        var (exitCode, output, error) = await RunCapturedAsync(builder, args);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("'childglobal' requires a subcommand", error);
        Assert.Contains("Available subcommands: alpha, beta", error);
        Assert.DoesNotContain("Unknown option", error);
    }

    [Fact]
    public async Task RootWithoutLocalOption_ChildGlobal_CompletionFilteredAtRootShownAtLeaf()
    {
        var rootLine = $"{ExecutableName} --";
        var rootBuilder = CreateBuilder()
            .AddCommand(new NoLocalRootCommand())
            .AddCommand(new ChildGlobalAlphaCommand())
            .AddCommand(new ChildGlobalBetaCommand());
        var rootResult = await RunCapturedAsync(rootBuilder, ["complete", "--position", rootLine.Length.ToString(), rootLine]);

        Assert.Equal(0, rootResult.ExitCode);
        Assert.Contains("--help", rootResult.Output);
        Assert.DoesNotContain("--globalenv", rootResult.Output);
        Assert.DoesNotContain("-g", rootResult.Output);
        Assert.True(string.IsNullOrWhiteSpace(rootResult.Error), $"Expected empty stderr but got: {rootResult.Error}");

        var leafLine = $"{ExecutableName} childglobal alpha -";
        var leafBuilder = CreateBuilder()
            .AddCommand(new NoLocalRootCommand())
            .AddCommand(new ChildGlobalAlphaCommand())
            .AddCommand(new ChildGlobalBetaCommand());
        var leafResult = await RunCapturedAsync(leafBuilder, ["complete", "--position", leafLine.Length.ToString(), leafLine]);

        Assert.Equal(0, leafResult.ExitCode);
        Assert.Contains("--globalenv", leafResult.Output);
        Assert.Contains("-g", leafResult.Output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Select(line => line.Trim()));
        Assert.True(string.IsNullOrWhiteSpace(leafResult.Error), $"Expected empty stderr but got: {leafResult.Error}");
    }

    [Fact]
    public async Task RootWithoutLocalOption_ChildGlobal_HelpFilteredAtRootShownAtLeaf()
    {
        var rootBuilder = CreateBuilder()
            .AddCommand(new NoLocalRootCommand())
            .AddCommand(new ChildGlobalAlphaCommand())
            .AddCommand(new ChildGlobalBetaCommand());
        var (rootCode, rootOutput, rootError) = await RunCapturedAsync(rootBuilder, ["--help"]);

        Assert.Equal(0, rootCode);
        Assert.True(string.IsNullOrWhiteSpace(rootError), $"Expected empty stderr but got: {rootError}");
        Assert.Contains("COMMANDS:", rootOutput);
        Assert.DoesNotContain("--globalenv", rootOutput);
        Assert.DoesNotContain("Child global.", rootOutput);

        var leafBuilder = CreateBuilder()
            .AddCommand(new NoLocalRootCommand())
            .AddCommand(new ChildGlobalAlphaCommand())
            .AddCommand(new ChildGlobalBetaCommand());
        var (leafCode, leafOutput, leafError) = await RunCapturedAsync(leafBuilder, ["childglobal", "alpha", "--help"]);

        Assert.Equal(0, leafCode);
        Assert.True(string.IsNullOrWhiteSpace(leafError), $"Expected empty stderr but got: {leafError}");
        Assert.Contains("--globalenv", leafOutput);
        Assert.Contains("Child global.", leafOutput);
    }

    [Theory]
    [InlineData("-m")]
    [InlineData("--rootmode")]
    public async Task SameShortDifferentLong_RootLocalShadow_BindsRoot(string token)
    {
        var root = new SameShortRootCommand();
        var alpha = new SameShortAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new SameShortBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, [token, "ROOT_VALUE"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("sameshort root mode=ROOT_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Equal("ROOT_VALUE", root.Mode);
        Assert.Null(alpha.Mode);
    }

    [Fact]
    public async Task SameShortDifferentLong_LeafShort_BindsLeaf()
    {
        var root = new SameShortRootCommand();
        var alpha = new SameShortAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new SameShortBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["sameshort", "alpha", "-m", "LEAF_VALUE"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("sameshort alpha mode=LEAF_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(root.Mode);
        Assert.Equal("LEAF_VALUE", alpha.Mode);
    }

    [Fact]
    public async Task SameShortDifferentLong_RootGlobalLong_ReportsUnknownOption()
    {
        var root = new SameShortRootCommand();
        var alpha = new SameShortAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new SameShortBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["--leafmode", "LEAF_VALUE"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --leafmode", error);
        Assert.DoesNotContain("LEAF_VALUE", error);
        Assert.DoesNotContain("does not match target type", error);
        Assert.Null(root.Mode);
        Assert.Null(alpha.Mode);
    }

    [Theory]
    [InlineData("-m")]
    [InlineData("--leafmode")]
    public async Task SameShortDifferentLong_GroupingGlobal_BindsLeaf(string token)
    {
        var root = new SameShortRootCommand();
        var alpha = new SameShortAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new SameShortBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["sameshort", token, "LEAF_VALUE", "alpha"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("sameshort alpha mode=LEAF_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(root.Mode);
        Assert.Equal("LEAF_VALUE", alpha.Mode);
    }

    [Fact]
    public async Task RootWithoutLocalShort_CombinedPromotedFlagAtRoot_ReportsUnknownShort()
    {
        var alpha = new QuietLeafAlphaCommand();
        var beta = new QuietLeafBetaCommand();
        var builder = CreateBuilder()
            .AddCommand(new QuietRootCommand())
            .AddCommand(alpha)
            .AddCommand(beta);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["-qq"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: -q", error);
        Assert.DoesNotContain("Unknown option: -qq", error);
        Assert.DoesNotContain("Unexpected argument", error);
        Assert.False(alpha.Quiet);
        Assert.False(beta.Quiet);
    }

    public static TheoryData<string[], string?> VerboseGlobalClusterCases => new()
    {
        { new[] { "-vg", "cg" }, "cg" },
        { new[] { "-vg" }, null },
        { new[] { "-vg", "foo" }, "foo" },
        { new[] { "-gv" }, null },
        { new[] { "-vg", "--help" }, null },
    };

    [Theory]
    [MemberData(nameof(VerboseGlobalClusterCases))]
    public async Task RootFlagWithPromotedValuedLeafCluster_ReportsUnknownLeafShort(string[] args, string? swallowedToken)
    {
        var root = new VerboseClusterRootCommand();
        var alpha = new VerboseClusterLeafAlphaCommand();
        var beta = new VerboseClusterLeafBetaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(beta);

        var (exitCode, output, error) = await RunCapturedAsync(builder, args);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: -g", error);
        Assert.DoesNotContain("Unknown option: -v", error);
        Assert.DoesNotContain("Missing value", error);
        if (swallowedToken != null)
            Assert.DoesNotContain(swallowedToken, error);
        Assert.False(root.Verbose);
        Assert.Null(alpha.GlobalEnv);
        Assert.Null(beta.GlobalEnv);
    }

    [Fact]
    public async Task AmbiguityRoot_ValuedShortWithNonBindableGlobalShort_GluesAsValue()
    {
        var root = new AmbiguityRootCommand();
        var alpha = new AmbiguityLeafAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new AmbiguityLeafBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["-xg"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("ambroot x=g y=False", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Equal("g", root.X);
        Assert.False(root.Y);
        Assert.Null(alpha.X);
        Assert.Null(alpha.G);
    }

    [Fact]
    public async Task AmbiguityRoot_TwoBindableShortsAfterValuedShort_ReportsAmbiguity()
    {
        var root = new AmbiguityRootCommand();
        var alpha = new AmbiguityLeafAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new AmbiguityLeafBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["-xy"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Option '-x' requires a value and must be last in a combined short cluster", error);
        Assert.DoesNotContain("-xy", error);
        Assert.Null(root.X);
        Assert.False(root.Y);
    }

    [Fact]
    public async Task AmbiguityLeaf_BothShortsBindable_ReportsAmbiguity()
    {
        var root = new AmbiguityRootCommand();
        var alpha = new AmbiguityLeafAlphaCommand();
        var builder = CreateBuilder().AddCommand(root).AddCommand(alpha).AddCommand(new AmbiguityLeafBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["ambroot", "alpha", "-xg"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Option '-x' requires a value and must be last in a combined short cluster", error);
        Assert.DoesNotContain("-xg", error);
        Assert.Null(root.X);
        Assert.Null(alpha.X);
        Assert.Null(alpha.G);
    }

    private static ApplicationBuilder CreateBuilder()
    {
        return ApplicationBuilder.Create()
            .SetExecutableName(ExecutableName)
            .SetExecutableTitle("Root Shadow Test")
            .SetExecutableDescription("Root-local shadow and promoted-global verification CLI.")
            .SetExecutableVersion("9.9.9");
    }

    private static string HelpSection(string output, string heading)
    {
        var lines = output.Replace("\r\n", "\n").Split('\n');
        var start = Array.FindIndex(lines, line => string.Equals(line.Trim(), heading, StringComparison.Ordinal));
        Assert.True(start >= 0, $"Expected help section '{heading}' in:{Environment.NewLine}{output}");

        var body = new List<string>();
        for (var index = start + 1; index < lines.Length; index++)
        {
            if (string.IsNullOrWhiteSpace(lines[index]) || !char.IsWhiteSpace(lines[index][0]))
                break;
            body.Add(lines[index]);
        }

        return string.Join("\n", body);
    }

    private static int CountOccurrences(string text, string value)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(value, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += value.Length;
        }

        return count;
    }

    private static async Task<(int ExitCode, string Output, string Error)> RunCapturedAsync(
        ApplicationBuilder builder,
        string[] args,
        IReadOnlyDictionary<string, string?>? environment = null)
    {
        await StateGate.WaitAsync();
        var priors = new Dictionary<string, string?>();
        try
        {
            if (environment is not null)
            {
                foreach (var (name, value) in environment)
                {
                    priors[name] = Environment.GetEnvironmentVariable(name);
                    Environment.SetEnvironmentVariable(name, value);
                }
            }

            var originalOut = Console.Out;
            var originalError = Console.Error;
            using var outWriter = new StringWriter();
            using var errorWriter = new StringWriter();
            Console.SetOut(outWriter);
            Console.SetError(errorWriter);
            try
            {
                var exitCode = await builder.RunAsync(args);
                outWriter.Flush();
                errorWriter.Flush();
                return (exitCode, outWriter.ToString(), errorWriter.ToString());
            }
            finally
            {
                Console.SetOut(originalOut);
                Console.SetError(originalError);
            }
        }
        finally
        {
            foreach (var (name, prior) in priors)
            {
                Environment.SetEnvironmentVariable(name, prior);
            }

            StateGate.Release();
        }
    }
}
