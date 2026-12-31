using ApplicationBuilderHelpers.Attributes;
using ApplicationBuilderHelpers.Extensions;
using Microsoft.Extensions.Hosting;

namespace ApplicationBuilderHelpers.Test.Cli.UnitTest;

/// <summary>
/// In-process pre-child option identity tests.
/// Logical identity distinguishes distinct local declarations while sharing
/// promoted-global groups and inherited property declarations: a pre-child
/// occurrence accepted on an ancestor is rejected as Unknown option (exit 2,
/// leaf-scoped footer) when the final target has no logically identical option,
/// even when names and canonical keys match. Promoted globals, inherited shared
/// bases, leaf-first usage, strict duplicate ordering, and help/version stay
/// intact. Runs in the non-parallel ConsoleDecoupling collection.
/// </summary>
[Collection("ConsoleDecoupling")]
public sealed class PreChildOptionIdentityTests
{
    private const string ExecutableName = "prechild-identity-test";
    private const string FilterPatternEnvironmentVariable = "PARKER_PRECHILD_FILTER_PATTERN";

    private static readonly SemaphoreSlim StateGate = new(1, 1);

    [Command("filter", "Filter parent command.")]
    public sealed class FilterParentCommand : Command
    {
        [CommandOption('p', "pattern", Description = "Parent filter pattern.")]
        public string? Pattern { get; set; }

        [CommandOption("scope", Description = "Parent-only scope.")]
        public string? Scope { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"filter parent pattern={Pattern ?? "null"} scope={Scope ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("filter apply", "Apply filters.")]
    public sealed class FilterApplyCommand : Command
    {
        [CommandOption('p', "pattern", Description = "Required apply pattern.", Required = true, EnvironmentVariable = FilterPatternEnvironmentVariable)]
        public string? Pattern { get; set; }

        [CommandArgument("target", Description = "Target log.", Position = 0, Required = true)]
        public string? Target { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"filter apply pattern={Pattern ?? "null"} target={Target ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("typediv", "Parent with a string pattern.")]
    public sealed class TypeDivergentParentCommand : Command
    {
        [CommandOption('p', "pattern", Description = "Parent string pattern.")]
        public string? Pattern { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"typediv parent pattern={Pattern ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("typediv run", "Leaf with a required integer pattern.")]
    public sealed class TypeDivergentLeafCommand : Command
    {
        [CommandOption('p', "pattern", Description = "Leaf integer pattern.", Required = true)]
        public int Pattern { get; set; }

        [CommandArgument("target", Description = "Target log.", Position = 0, Required = true)]
        public string? Target { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"typediv run pattern={Pattern} target={Target ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("flagstr", "Parent with a boolean flag.")]
    public sealed class FlagStringParentCommand : Command
    {
        [CommandOption('f', "force", Description = "Parent force flag.")]
        public bool Force { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"flagstr parent force={Force}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("flagstr run", "Leaf with a required string force option.")]
    public sealed class FlagStringLeafCommand : Command
    {
        [CommandOption('f', "force", Description = "Leaf force value.", Required = true)]
        public string? Force { get; set; }

        [CommandArgument("target", Description = "Target log.", Position = 0, Required = true)]
        public string? Target { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"flagstr run force={Force ?? "null"} target={Target ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("colowner", "Parent owning a tag collection.")]
    public sealed class CollectionOwnerParentCommand : Command
    {
        [CommandOption('t', "tag", Description = "Parent tags.")]
        public string[] Tags { get; set; } = [];

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"colowner parent tags={string.Join(",", Tags)}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("colowner run", "Leaf owning a distinct tag collection.")]
    public sealed class CollectionOwnerLeafCommand : Command
    {
        [CommandOption('t', "tag", Description = "Leaf tags.", Required = true)]
        public string[]? Tags { get; set; }

        [CommandArgument("target", Description = "Target log.", Position = 0, Required = true)]
        public string? Target { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"colowner run tags={(Tags is null ? "null" : string.Join(",", Tags))} target={Target ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("defaultleaf", "Parent with its own mode option.")]
    public sealed class DefaultLeafParentCommand : Command
    {
        [CommandOption("mode", Description = "Parent mode.")]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"defaultleaf parent mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("defaultleaf run", "Leaf with an initialized mode option.")]
    public sealed class DefaultLeafRunCommand : Command
    {
        [CommandOption("mode", Description = "Leaf mode.")]
        public string Mode { get; set; } = "leaf-default";

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"defaultleaf run mode={Mode}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("sameopt", "Parent with an optional pattern.")]
    public sealed class SameOptionalParentCommand : Command
    {
        [CommandOption('p', "pattern", Description = "Optional pattern.")]
        public string? Pattern { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"sameopt parent pattern={Pattern ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("sameopt apply", "Leaf with the same optional pattern.")]
    public sealed class SameOptionalLeafCommand : Command
    {
        [CommandOption('p', "pattern", Description = "Optional pattern.")]
        public string? Pattern { get; set; }

        [CommandArgument("target", Description = "Target log.", Position = 0, Required = true)]
        public string? Target { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"sameopt apply pattern={Pattern ?? "null"} target={Target ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("sameopt block", "Sibling blocking global promotion.")]
    public sealed class SameOptionalBlockCommand : Command
    {
        [CommandOption('p', "pattern", Description = "Optional pattern.", Required = true)]
        public string? Pattern { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"sameopt block pattern={Pattern ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("samereq", "Parent with a required pattern.")]
    public sealed class SameRequiredParentCommand : Command
    {
        [CommandOption('p', "pattern", Description = "Required pattern.", Required = true)]
        public string? Pattern { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"samereq parent pattern={Pattern ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("samereq apply", "Leaf with the same required pattern.")]
    public sealed class SameRequiredLeafCommand : Command
    {
        [CommandOption('p', "pattern", Description = "Required pattern.", Required = true)]
        public string? Pattern { get; set; }

        [CommandArgument("target", Description = "Target log.", Position = 0, Required = true)]
        public string? Target { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"samereq apply pattern={Pattern ?? "null"} target={Target ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("samereq block", "Sibling blocking global promotion.")]
    public sealed class SameRequiredBlockCommand : Command
    {
        [CommandOption('p', "pattern", Description = "Required pattern.")]
        public string? Pattern { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"samereq block pattern={Pattern ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("globalone", "First leaf with a promoted scalar option.")]
    public sealed class GlobalSharedOneCommand : Command
    {
        [CommandOption('s', "shared", Description = "Shared scalar.")]
        public string? Shared { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"globalone shared={Shared ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("globaltwo", "Second leaf with a promoted scalar option.")]
    public sealed class GlobalSharedTwoCommand : Command
    {
        [CommandOption('s', "shared", Description = "Shared scalar.")]
        public string? Shared { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"globaltwo shared={Shared ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("globaltagone", "First leaf with a promoted tag collection.")]
    public sealed class GlobalTagOneCommand : Command
    {
        [CommandOption('t', "tag", Description = "Global tags.")]
        public string[] Tags { get; set; } = [];

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"globaltagone tags={string.Join(",", Tags)}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("globaltagtwo", "Second leaf with a promoted tag collection.")]
    public sealed class GlobalTagTwoCommand : Command
    {
        [CommandOption('t', "tag", Description = "Global tags.")]
        public string[] Tags { get; set; } = [];

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"globaltagtwo tags={string.Join(",", Tags)}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("syntheticgroup one", "First leaf under a synthetic grouping node.")]
    public sealed class SyntheticGroupOneCommand : Command
    {
        [CommandOption('g', "globalmode", Description = "Global mode.")]
        public string? GlobalMode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"syntheticgroup one globalmode={GlobalMode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("syntheticgroup two", "Second leaf under a synthetic grouping node.")]
    public sealed class SyntheticGroupTwoCommand : Command
    {
        [CommandOption('g', "globalmode", Description = "Global mode.")]
        public string? GlobalMode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"syntheticgroup two globalmode={GlobalMode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    public abstract class SharedGreetingBase : Command
    {
        [CommandOption('g', "greeting", Description = "Greeting value.")]
        public string Greeting { get; set; } = "hello";
    }

    [Command("baseleaves one", "First leaf inheriting a shared base option.")]
    public sealed class BaseLeavesOneCommand : SharedGreetingBase
    {
        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"baseleaves one greeting={Greeting}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("baseleaves two", "Second leaf inheriting a shared base option.")]
    public sealed class BaseLeavesTwoCommand : SharedGreetingBase
    {
        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"baseleaves two greeting={Greeting}");
            return ValueTask.CompletedTask;
        }
    }

    public abstract class SharedParentChildBase : Command
    {
        [CommandOption('s', "sharedbase", Description = "Shared base value.")]
        public string? SharedBase { get; set; }
    }

    [Command("sharebase", "Concrete parent sharing a base option.")]
    public sealed class ShareBaseParentCommand : SharedParentChildBase
    {
        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"sharebase parent sharedbase={SharedBase ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("sharebase child", "Child sharing the parent base option.")]
    public sealed class ShareBaseChildCommand : SharedParentChildBase
    {
        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"sharebase child sharedbase={SharedBase ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("sharebase block", "Sibling blocking promotion for the shared base option.")]
    public sealed class ShareBaseBlockCommand : Command
    {
        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine("sharebase block ran");
            return ValueTask.CompletedTask;
        }
    }

    [Command("abstractshare", "Abstract grouping base for a shared option.")]
    public abstract class AbstractShareBase : Command
    {
        [CommandOption('s', "sharedgroup", Description = "Shared group value.")]
        public string? SharedGroup { get; set; }
    }

    [Command("abstractshare leaf", "Leaf inheriting the abstract grouping base option.")]
    public sealed class AbstractShareLeafCommand : AbstractShareBase
    {
        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"abstractshare leaf sharedgroup={SharedGroup ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("abstractshare block", "Sibling blocking promotion for the abstract grouping option.")]
    public sealed class AbstractShareBlockCommand : Command
    {
        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine("abstractshare block ran");
            return ValueTask.CompletedTask;
        }
    }

    [Command("shortonly", "Parent exposing a short form of the pattern option.")]
    public sealed class ShortOnlyParentCommand : Command
    {
        [CommandOption('p')]
        public string? Pattern { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"shortonly parent pattern={Pattern ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("shortonly exec", "Leaf with a long-only pattern option.")]
    public sealed class ShortOnlyLeafCommand : Command
    {
        [CommandOption("pattern", Description = "Leaf long pattern.")]
        public string? Pattern { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"shortonly exec pattern={Pattern ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command(description: "Root with its own pattern option.")]
    public sealed class RootPatternCommand : Command
    {
        [CommandOption('p', "pattern", Description = "Root pattern.")]
        public string? Pattern { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"root only pattern={Pattern ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("rootleaf one", "Root leaf with its own required pattern.")]
    public sealed class RootLeafOneCommand : Command
    {
        [CommandOption('p', "pattern", Description = "Leaf pattern.", Required = true)]
        public string? Pattern { get; set; }

        [CommandArgument("target", Description = "Target log.", Position = 0, Required = true)]
        public string? Target { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"rootleaf one pattern={Pattern ?? "null"} target={Target ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("rootleaf two", "Second root leaf without a pattern option.")]
    public sealed class RootLeafTwoCommand : Command
    {
        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine("rootleaf two ran");
            return ValueTask.CompletedTask;
        }
    }

    [Command(description: "Root with its own mode option shared by leaves.")]
    public sealed class PromotedRootModeCommand : Command
    {
        [CommandOption('m', "mode", Description = "Root mode.")]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"root mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("rootgroup alpha", "First leaf sharing the root signature.")]
    public sealed class RootGroupAlphaCommand : Command
    {
        [CommandOption('m', "mode", Description = "Leaf mode.")]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"rootgroup alpha mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("rootgroup beta", "Second leaf sharing the root signature.")]
    public sealed class RootGroupBetaCommand : Command
    {
        [CommandOption('m', "mode", Description = "Leaf mode.")]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"rootgroup beta mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command(description: "Root with an identical shared mode option.")]
    public sealed class PromotedRootSharedModeCommand : Command
    {
        [CommandOption('m', "mode", Description = "Shared mode.")]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"rootsame root mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("rootsame alpha", "First leaf with the identical shared mode option.")]
    public sealed class RootSharedAlphaCommand : Command
    {
        [CommandOption('m', "mode", Description = "Shared mode.")]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"rootsame alpha mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Command("rootsame beta", "Second leaf with the identical shared mode option.")]
    public sealed class RootSharedBetaCommand : Command
    {
        [CommandOption('m', "mode", Description = "Shared mode.")]
        public string? Mode { get; set; }

        protected override ValueTask Run(ApplicationHost<HostApplicationBuilder> applicationHost, CancellationToken cancellationToken)
        {
            Console.WriteLine($"rootsame beta mode={Mode ?? "null"}");
            return ValueTask.CompletedTask;
        }
    }

    [Fact]
    public async Task DivergentParentLeaf_PreChildPattern_ReportsUnknownOption()
    {
        var parent = new FilterParentCommand();
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["filter", "--pattern", "parent", "apply", "target.log"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --pattern", error);
        Assert.DoesNotContain("parent", error);
        Assert.Contains($"Run '{ExecutableName} filter apply --help' for more information on specific command options.", error);
        Assert.Contains($"Run '{ExecutableName} --version' to show version information.", error);
        Assert.DoesNotContain("Missing required option", error);
        Assert.Null(parent.Pattern);
        Assert.Null(leaf.Pattern);
        Assert.Null(leaf.Target);
    }

    [Fact]
    public async Task DivergentParentLeaf_LeafWithoutPattern_ReportsMissingRequired()
    {
        var parent = new FilterParentCommand();
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["filter", "apply", "target.log"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Missing required option: -p, --pattern", error);
        Assert.DoesNotContain("Unknown option", error);
        Assert.Contains($"Run '{ExecutableName} filter apply --help' for more information on specific command options.", error);
        Assert.Null(parent.Pattern);
        Assert.Null(leaf.Pattern);
    }

    [Fact]
    public async Task DivergentParentLeaf_PatternAfterLeaf_ReportsUnknownOption()
    {
        var parent = new FilterParentCommand();
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["filter", "--pattern", "parent", "apply", "--pattern", "leaf", "target.log"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --pattern", error);
        Assert.DoesNotContain("parent", error);
        Assert.DoesNotContain("leaf", error);
        Assert.Null(parent.Pattern);
        Assert.Null(leaf.Pattern);
        Assert.Null(leaf.Target);
    }

    [Fact]
    public async Task DivergentParentLeaf_LeafFirstPattern_BindsLeaf()
    {
        var parent = new FilterParentCommand();
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["filter", "apply", "--pattern", "x", "target.log"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("filter apply pattern=x target=target.log", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(parent.Pattern);
        Assert.Equal("x", leaf.Pattern);
        Assert.Equal("target.log", leaf.Target);
    }

    [Fact]
    public async Task DivergentParentLeaf_PatternAfterLeafTarget_BindsLeaf()
    {
        var parent = new FilterParentCommand();
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["filter", "apply", "target.log", "--pattern", "y"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("filter apply pattern=y target=target.log", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(parent.Pattern);
        Assert.Equal("y", leaf.Pattern);
    }

    [Theory]
    [InlineData("long-space", "--pattern")]
    [InlineData("long-equals", "--pattern")]
    [InlineData("short-space", "-p")]
    [InlineData("short-equals", "-p")]
    [InlineData("short-attached", "-p")]
    public async Task DivergentParentLeaf_PreChildPatternSpellings_ReportUnknownOption(string form, string expectedOption)
    {
        const string value = "SpellingValue";
        var args = form switch
        {
            "long-space" => new[] { "filter", "--pattern", value, "apply", "target.log" },
            "long-equals" => new[] { "filter", $"--pattern={value}", "apply", "target.log" },
            "short-space" => new[] { "filter", "-p", value, "apply", "target.log" },
            "short-equals" => new[] { "filter", $"-p={value}", "apply", "target.log" },
            "short-attached" => new[] { "filter", $"-p{value}", "apply", "target.log" },
            _ => throw new ArgumentOutOfRangeException(nameof(form)),
        };
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder().AddCommand(new FilterParentCommand()).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, args);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains($"Unknown option: {expectedOption}", error);
        Assert.DoesNotContain(value, error);
        Assert.Contains($"Run '{ExecutableName} filter apply --help' for more information on specific command options.", error);
        Assert.Null(leaf.Pattern);
        Assert.Null(leaf.Target);
    }

    [Fact]
    public async Task DivergentParentLeaf_ParentOnlyRun_BindsParentOption()
    {
        var parent = new FilterParentCommand();
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["filter", "--pattern", "parent-only"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("filter parent pattern=parent-only scope=null", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Equal("parent-only", parent.Pattern);
        Assert.Null(leaf.Pattern);
    }

    [Fact]
    public async Task DivergentParentLeaf_ParentOnlyScope_ReportsUnknownOption()
    {
        var parent = new FilterParentCommand();
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["filter", "--scope", "SCOPE_VALUE", "apply", "target.log"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --scope", error);
        Assert.DoesNotContain("SCOPE_VALUE", error);
        Assert.Contains($"Run '{ExecutableName} filter apply --help' for more information on specific command options.", error);
        Assert.Null(parent.Scope);
        Assert.Null(leaf.Pattern);
    }

    [Fact]
    public async Task StrictMode_ParentAndLeafOccurrenceOnce_ReportsUnknownBeforeDuplicate()
    {
        var parent = new FilterParentCommand();
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder()
            .SetRejectDuplicateOptions(true)
            .AddCommand(parent)
            .AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["filter", "--pattern", "PARENT_VALUE", "apply", "--pattern", "LEAF_VALUE", "target.log"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --pattern", error);
        Assert.DoesNotContain("Duplicate option", error);
        Assert.DoesNotContain("PARENT_VALUE", error);
        Assert.DoesNotContain("LEAF_VALUE", error);
        Assert.Null(parent.Pattern);
        Assert.Null(leaf.Pattern);
    }

    [Fact]
    public async Task StrictMode_RepeatedLeafPattern_ReportsDuplicate()
    {
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder()
            .SetRejectDuplicateOptions(true)
            .AddCommand(new FilterParentCommand())
            .AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["filter", "apply", "--pattern", "first", "--pattern", "second", "target.log"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Duplicate option: -p, --pattern", error);
        Assert.DoesNotContain("Unknown option", error);
        Assert.Null(leaf.Pattern);
    }

    [Fact]
    public async Task DivergentParentLeaf_PreChildPatternWithTrailingHelp_ReportsUnknownOption()
    {
        var builder = CreateBuilder()
            .AddCommand(new FilterParentCommand())
            .AddCommand(new FilterApplyCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["filter", "--pattern", "PARENT_VALUE", "apply", "--help"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --pattern", error);
        Assert.DoesNotContain("PARENT_VALUE", error);
        Assert.DoesNotContain($"filter apply --help", error);
        Assert.Contains($"Run '{ExecutableName} --version' to show version information.", error);
    }

    [Fact]
    public async Task DivergentParentLeaf_PreChildPatternWithTrailingVersion_ReportsUnknownOption()
    {
        var builder = CreateBuilder()
            .AddCommand(new FilterParentCommand())
            .AddCommand(new FilterApplyCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["filter", "--pattern", "PARENT_VALUE", "apply", "--version"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --pattern", error);
        Assert.DoesNotContain("PARENT_VALUE", error);
        Assert.Contains($"Run '{ExecutableName} filter apply --help' for more information on specific command options.", error);
        Assert.Contains($"Run '{ExecutableName} --version' to show version information.", error);
    }

    [Fact]
    public async Task TypeDivergent_PreChildStringValue_ReportsUnknownBeforeLeafConversion()
    {
        const string invalidInteger = "notanumber";
        var parent = new TypeDivergentParentCommand();
        var leaf = new TypeDivergentLeafCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["typediv", "--pattern", invalidInteger, "run", "target.log"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --pattern", error);
        Assert.DoesNotContain(invalidInteger, error);
        Assert.DoesNotContain("Invalid", error);
        Assert.DoesNotContain("Int32", error);
        Assert.Contains($"Run '{ExecutableName} typediv run --help' for more information on specific command options.", error);
        Assert.Null(parent.Pattern);
        Assert.Equal(0, leaf.Pattern);
        Assert.Null(leaf.Target);
    }

    [Fact]
    public async Task TypeDivergent_PreChildNumericValue_ReportsUnknownWithoutBindingLeaf()
    {
        var parent = new TypeDivergentParentCommand();
        var leaf = new TypeDivergentLeafCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["typediv", "--pattern", "42", "run", "target.log"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --pattern", error);
        Assert.DoesNotContain("42", error);
        Assert.Null(parent.Pattern);
        Assert.Equal(0, leaf.Pattern);
        Assert.Null(leaf.Target);
    }

    [Fact]
    public async Task TypeDivergent_LeafFirstInteger_BindsLeaf()
    {
        var parent = new TypeDivergentParentCommand();
        var leaf = new TypeDivergentLeafCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["typediv", "run", "--pattern", "42", "target.log"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("typediv run pattern=42 target=target.log", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(parent.Pattern);
        Assert.Equal(42, leaf.Pattern);
    }

    [Theory]
    [InlineData("--force", "--force")]
    [InlineData("--force=true", "--force")]
    [InlineData("-f", "-f")]
    public async Task FlagStringDivergent_PreChildFlag_ReportsUnknownOption(string token, string expectedOption)
    {
        var parent = new FlagStringParentCommand();
        var leaf = new FlagStringLeafCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["flagstr", token, "run", "target.log"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains($"Unknown option: {expectedOption}", error);
        Assert.Contains($"Run '{ExecutableName} flagstr run --help' for more information on specific command options.", error);
        Assert.False(parent.Force);
        Assert.Null(leaf.Force);
        Assert.Null(leaf.Target);
    }

    [Fact]
    public async Task CollectionOwners_PreChildAndLeafValues_DoNotAccumulateOrBind()
    {
        const string parentTag = "ALPHA_TAG";
        const string leafTag = "BETA_TAG";
        var parent = new CollectionOwnerParentCommand();
        var leaf = new CollectionOwnerLeafCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["colowner", "--tag", parentTag, "run", "--tag", leafTag, "target.log"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --tag", error);
        Assert.DoesNotContain(parentTag, error);
        Assert.DoesNotContain(leafTag, error);
        Assert.Contains($"Run '{ExecutableName} colowner run --help' for more information on specific command options.", error);
        Assert.Empty(parent.Tags);
        Assert.Null(leaf.Tags);
        Assert.Null(leaf.Target);
    }

    [Fact]
    public async Task CollectionOwners_LeafFirstValues_AccumulateOnLeafOnly()
    {
        var parent = new CollectionOwnerParentCommand();
        var leaf = new CollectionOwnerLeafCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["colowner", "run", "--tag", "ALPHA_TAG", "--tag", "BETA_TAG", "target.log"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("colowner run tags=ALPHA_TAG,BETA_TAG target=target.log", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Empty(parent.Tags);
        Assert.Equal(new[] { "ALPHA_TAG", "BETA_TAG" }, leaf.Tags);
    }

    [Fact]
    public async Task DivergentScalar_ParentAndLeafOccurrences_DoNotMergeOrLeak()
    {
        const string parentValue = "PARENT_SCALAR";
        const string leafValue = "LEAF_SCALAR";
        var parent = new FilterParentCommand();
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["filter", "--pattern", parentValue, "apply", "--pattern", leafValue, "target.log"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --pattern", error);
        Assert.DoesNotContain(parentValue, error);
        Assert.DoesNotContain(leafValue, error);
        Assert.Null(parent.Pattern);
        Assert.Null(leaf.Pattern);
        Assert.Null(leaf.Target);
    }

    [Fact]
    public async Task ParentPreChild_WithLeafEnvironmentSet_StillReportsUnknownOption()
    {
        const string envValue = "ENV_LEAF_VALUE";
        const string parentValue = "PARENT_VALUE";
        var parent = new FilterParentCommand();
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(
            builder,
            ["filter", "--pattern", parentValue, "apply", "target.log"],
            new Dictionary<string, string?> { [FilterPatternEnvironmentVariable] = envValue });

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --pattern", error);
        Assert.DoesNotContain(envValue, error);
        Assert.DoesNotContain(parentValue, error);
        Assert.Null(parent.Pattern);
        Assert.Null(leaf.Pattern);
        Assert.Null(leaf.Target);
    }

    [Fact]
    public async Task LeafFirst_WithEnvironmentSet_BindsLeafFromEnvironment()
    {
        const string envValue = "ENV_LEAF_VALUE";
        var parent = new FilterParentCommand();
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(
            builder,
            ["filter", "apply", "target.log"],
            new Dictionary<string, string?> { [FilterPatternEnvironmentVariable] = envValue });

        Assert.Equal(0, exitCode);
        Assert.Contains($"filter apply pattern={envValue} target=target.log", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(parent.Pattern);
        Assert.Equal(envValue, leaf.Pattern);
    }

    [Fact]
    public async Task LeafBarePattern_WithEnvironmentSet_ReportsMissingRequired()
    {
        const string envValue = "ENV_LEAF_VALUE";
        var parent = new FilterParentCommand();
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(
            builder,
            ["filter", "apply", "target.log", "--pattern"],
            new Dictionary<string, string?> { [FilterPatternEnvironmentVariable] = envValue });

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Missing required option: -p, --pattern", error);
        Assert.DoesNotContain(envValue, error);
        Assert.Null(parent.Pattern);
        Assert.Null(leaf.Pattern);
    }

    [Fact]
    public async Task ParentPreChild_WithLeafBareRequiredPattern_ReportsUnknownBeforeMissing()
    {
        var parent = new FilterParentCommand();
        var leaf = new FilterApplyCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["filter", "--pattern", "PARENT_BARE", "apply", "--pattern"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --pattern", error);
        Assert.DoesNotContain("Missing required option", error);
        Assert.DoesNotContain("Missing value for option", error);
        Assert.Null(parent.Pattern);
        Assert.Null(leaf.Pattern);
        Assert.Null(leaf.Target);
    }

    [Fact]
    public async Task ParentPreChild_DoesNotMutateLeafDefault()
    {
        var parent = new DefaultLeafParentCommand();
        var leaf = new DefaultLeafRunCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["defaultleaf", "--mode", "PARENT_MODE", "run"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --mode", error);
        Assert.DoesNotContain("PARENT_MODE", error);
        Assert.DoesNotContain("leaf-default", output);
        Assert.Null(parent.Mode);
        Assert.Equal("leaf-default", leaf.Mode);
    }

    [Fact]
    public async Task LeafDefault_Run_UsesLeafDefault()
    {
        var parent = new DefaultLeafParentCommand();
        var leaf = new DefaultLeafRunCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["defaultleaf", "run"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("defaultleaf run mode=leaf-default", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(parent.Mode);
        Assert.Equal("leaf-default", leaf.Mode);
    }

    [Fact]
    public async Task IdenticalOptionalSignature_SiblingBlocksPromotion_RejectsPreChild()
    {
        var parent = new SameOptionalParentCommand();
        var leaf = new SameOptionalLeafCommand();
        var builder = CreateBuilder()
            .AddCommand(parent)
            .AddCommand(leaf)
            .AddCommand(new SameOptionalBlockCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["sameopt", "--pattern", "PARENT_VALUE", "apply", "target.log"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --pattern", error);
        Assert.Contains($"Run '{ExecutableName} sameopt apply --help' for more information on specific command options.", error);
        Assert.Null(parent.Pattern);
        Assert.Null(leaf.Pattern);
        Assert.Null(leaf.Target);
    }

    [Fact]
    public async Task IdenticalRequiredSignature_SiblingBlocksPromotion_RejectsPreChild()
    {
        var parent = new SameRequiredParentCommand();
        var leaf = new SameRequiredLeafCommand();
        var builder = CreateBuilder()
            .AddCommand(parent)
            .AddCommand(leaf)
            .AddCommand(new SameRequiredBlockCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["samereq", "--pattern", "PARENT_VALUE", "apply", "target.log"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: --pattern", error);
        Assert.DoesNotContain("Missing required option", error);
        Assert.Contains($"Run '{ExecutableName} samereq apply --help' for more information on specific command options.", error);
        Assert.Null(parent.Pattern);
        Assert.Null(leaf.Pattern);
    }

    [Theory]
    [InlineData("long-space")]
    [InlineData("long-equals")]
    [InlineData("short-space")]
    [InlineData("short-equals")]
    [InlineData("short-attached")]
    public async Task PromotedGlobal_PreChildSpellings_BindLeaf(string form)
    {
        const string value = "GLOBAL_VALUE";
        var args = form switch
        {
            "long-space" => new[] { "--shared", value, "globalone" },
            "long-equals" => new[] { $"--shared={value}", "globalone" },
            "short-space" => new[] { "-s", value, "globalone" },
            "short-equals" => new[] { $"-s={value}", "globalone" },
            "short-attached" => new[] { $"-s{value}", "globalone" },
            _ => throw new ArgumentOutOfRangeException(nameof(form)),
        };
        var builder = CreateBuilder()
            .AddCommand<GlobalSharedOneCommand>()
            .AddCommand<GlobalSharedTwoCommand>();

        var (exitCode, output, error) = await RunCapturedAsync(builder, args);

        Assert.Equal(0, exitCode);
        Assert.Contains("globalone shared=GLOBAL_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
    }

    [Fact]
    public async Task PromotedGlobal_LeafFirst_BindsLeaf()
    {
        var builder = CreateBuilder()
            .AddCommand<GlobalSharedOneCommand>()
            .AddCommand<GlobalSharedTwoCommand>();

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["globalone", "--shared=GLOBAL_VALUE"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("globalone shared=GLOBAL_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
    }

    [Fact]
    public async Task PromotedGlobal_PreChildBeforeLeafAndLeafOccurrences_LastValueWins()
    {
        var builder = CreateBuilder()
            .AddCommand<GlobalSharedOneCommand>()
            .AddCommand<GlobalSharedTwoCommand>();

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["--shared", "FIRST_VALUE", "globalone", "--shared", "SECOND_VALUE"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("globalone shared=SECOND_VALUE", output);
        Assert.DoesNotContain("FIRST_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
    }

    [Fact]
    public async Task PromotedGlobal_RepeatedPreChildOccurrences_LastValueWins()
    {
        var builder = CreateBuilder()
            .AddCommand<GlobalSharedOneCommand>()
            .AddCommand<GlobalSharedTwoCommand>();

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["--shared", "FIRST_VALUE", "--shared", "SECOND_VALUE", "globalone"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("globalone shared=SECOND_VALUE", output);
        Assert.DoesNotContain("FIRST_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
    }

    [Fact]
    public async Task PromotedGlobal_StrictPreChildAndLeafOccurrences_ReportDuplicate()
    {
        var builder = CreateBuilder()
            .SetRejectDuplicateOptions(true)
            .AddCommand<GlobalSharedOneCommand>()
            .AddCommand<GlobalSharedTwoCommand>();

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["--shared", "FIRST_VALUE", "globalone", "--shared", "SECOND_VALUE"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Duplicate option: -s, --shared", error);
        Assert.DoesNotContain("Unknown option", error);
        Assert.DoesNotContain("FIRST_VALUE", error);
        Assert.DoesNotContain("SECOND_VALUE", error);
    }

    [Fact]
    public async Task PromotedGlobalCollection_PreChildAndLeafValues_AccumulateInOrder()
    {
        var builder = CreateBuilder()
            .AddCommand<GlobalTagOneCommand>()
            .AddCommand<GlobalTagTwoCommand>();

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["--tag", "ALPHA_TAG", "globaltagone", "--tag", "BETA_TAG"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("globaltagone tags=ALPHA_TAG,BETA_TAG", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
    }

    [Fact]
    public async Task PromotedGlobalCollection_RepeatedPreChildValues_AccumulateInOrder()
    {
        var builder = CreateBuilder()
            .AddCommand<GlobalTagOneCommand>()
            .AddCommand<GlobalTagTwoCommand>();

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["--tag", "ALPHA_TAG", "--tag", "BETA_TAG", "globaltagone"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("globaltagone tags=ALPHA_TAG,BETA_TAG", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task PromotedGlobal_PreChildAcrossSyntheticGrouping_BindsLeaf(bool rootFirst)
    {
        var builder = CreateBuilder()
            .AddCommand<SyntheticGroupOneCommand>()
            .AddCommand<SyntheticGroupTwoCommand>();
        var args = rootFirst
            ? new[] { "--globalmode", "GROUP_VALUE", "syntheticgroup", "one" }
            : new[] { "syntheticgroup", "--globalmode", "GROUP_VALUE", "one" };

        var (exitCode, output, error) = await RunCapturedAsync(builder, args);

        Assert.Equal(0, exitCode);
        Assert.Contains("syntheticgroup one globalmode=GROUP_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
    }

    [Fact]
    public async Task InheritedSharedBase_PreChildGreeting_BindsLeaf()
    {
        var builder = CreateBuilder()
            .AddCommand<BaseLeavesOneCommand>()
            .AddCommand<BaseLeavesTwoCommand>();

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["--greeting", "hi", "baseleaves", "one"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("baseleaves one greeting=hi", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
    }

    [Theory]
    [InlineData("space")]
    [InlineData("equals")]
    [InlineData("attached")]
    public async Task ShortOnlyParentOntoLongLeaf_ReportsUnknownOption(string form)
    {
        const string value = "PARENT_VALUE";
        var args = form switch
        {
            "space" => new[] { "shortonly", "-p", value, "exec" },
            "equals" => new[] { "shortonly", $"-p={value}", "exec" },
            "attached" => new[] { "shortonly", $"-p{value}", "exec" },
            _ => throw new ArgumentOutOfRangeException(nameof(form)),
        };
        var parent = new ShortOnlyParentCommand();
        var leaf = new ShortOnlyLeafCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, args);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("Unknown option: -p", error);
        Assert.DoesNotContain(value, error);
        Assert.Contains($"Run '{ExecutableName} shortonly exec --help' for more information on specific command options.", error);
        Assert.Null(parent.Pattern);
        Assert.Null(leaf.Pattern);
    }

    [Fact]
    public async Task ShortOnlyParentOntoLongLeaf_LeafFirstLongForm_BindsLeaf()
    {
        var parent = new ShortOnlyParentCommand();
        var leaf = new ShortOnlyLeafCommand();
        var builder = CreateBuilder().AddCommand(parent).AddCommand(leaf);

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["shortonly", "exec", "--pattern", "LEAF_VALUE"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("shortonly exec pattern=LEAF_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(parent.Pattern);
        Assert.Equal("LEAF_VALUE", leaf.Pattern);
    }

    [Theory]
    [InlineData("long-space", "--pattern")]
    [InlineData("long-equals", "--pattern")]
    [InlineData("short-space", "-p")]
    [InlineData("short-equals", "-p")]
    [InlineData("short-attached", "-p")]
    public async Task RootPreChildPatternSpellings_ReportUnknownOption(string form, string expectedOption)
    {
        const string value = "RootSpellingValue";
        var args = form switch
        {
            "long-space" => new[] { "--pattern", value, "rootleaf", "one", "target.log" },
            "long-equals" => new[] { $"--pattern={value}", "rootleaf", "one", "target.log" },
            "short-space" => new[] { "-p", value, "rootleaf", "one", "target.log" },
            "short-equals" => new[] { $"-p={value}", "rootleaf", "one", "target.log" },
            "short-attached" => new[] { $"-p{value}", "rootleaf", "one", "target.log" },
            _ => throw new ArgumentOutOfRangeException(nameof(form)),
        };
        var root = new RootPatternCommand();
        var leaf = new RootLeafOneCommand();
        var builder = CreateBuilder()
            .AddCommand(root)
            .AddCommand(leaf)
            .AddCommand(new RootLeafTwoCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, args);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains($"Unknown option: {expectedOption}", error);
        Assert.DoesNotContain(value, error);
        Assert.Contains($"Run '{ExecutableName} rootleaf one --help' for more information on specific command options.", error);
        Assert.Null(root.Pattern);
        Assert.Null(leaf.Pattern);
        Assert.Null(leaf.Target);
    }

    [Fact]
    public async Task RootOwnPattern_RootOnlyRun_BindsRoot()
    {
        var root = new RootPatternCommand();
        var leaf = new RootLeafOneCommand();
        var builder = CreateBuilder()
            .AddCommand(root)
            .AddCommand(leaf)
            .AddCommand(new RootLeafTwoCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["--pattern", "ROOT_ONLY"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("root only pattern=ROOT_ONLY", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Equal("ROOT_ONLY", root.Pattern);
        Assert.Null(leaf.Pattern);
    }

    [Fact]
    public async Task RootLeafFirstPattern_BindsLeaf()
    {
        var root = new RootPatternCommand();
        var leaf = new RootLeafOneCommand();
        var builder = CreateBuilder()
            .AddCommand(root)
            .AddCommand(leaf)
            .AddCommand(new RootLeafTwoCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["rootleaf", "one", "--pattern", "LEAF_PATTERN", "target.log"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("rootleaf one pattern=LEAF_PATTERN target=target.log", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(root.Pattern);
        Assert.Equal("LEAF_PATTERN", leaf.Pattern);
    }

    [Fact]
    public async Task PromotedRootOption_BeforeSyntheticGroupingNode_ReachesRequiresSubcommand()
    {
        var root = new PromotedRootModeCommand();
        var alpha = new RootGroupAlphaCommand();
        var builder = CreateBuilder()
            .AddCommand(root)
            .AddCommand(alpha)
            .AddCommand(new RootGroupBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["rootgroup", "--mode", "GROUP_VALUE"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("'rootgroup' requires a subcommand", error);
        Assert.Contains("Available subcommands: alpha, beta", error);
        Assert.DoesNotContain("Unknown option: --mode", error);
        Assert.Null(root.Mode);
        Assert.Null(alpha.Mode);
    }

    [Fact]
    public async Task PromotedRootOption_BeforeSyntheticGroupingLeaf_BindsLeaf()
    {
        var root = new PromotedRootModeCommand();
        var alpha = new RootGroupAlphaCommand();
        var builder = CreateBuilder()
            .AddCommand(root)
            .AddCommand(alpha)
            .AddCommand(new RootGroupBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["rootgroup", "--mode", "GROUP_VALUE", "alpha"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("rootgroup alpha mode=GROUP_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(root.Mode);
        Assert.Equal("GROUP_VALUE", alpha.Mode);
    }

    [Fact]
    public async Task PromotedRootSharedOption_BeforeSyntheticGroupingNode_ReachesRequiresSubcommand()
    {
        var root = new PromotedRootSharedModeCommand();
        var alpha = new RootSharedAlphaCommand();
        var builder = CreateBuilder()
            .AddCommand(root)
            .AddCommand(alpha)
            .AddCommand(new RootSharedBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["rootsame", "--mode", "GROUP_VALUE"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains("'rootsame' requires a subcommand", error);
        Assert.Contains("Available subcommands: alpha, beta", error);
        Assert.DoesNotContain("Unknown option: --mode", error);
        Assert.Null(root.Mode);
        Assert.Null(alpha.Mode);
    }

    [Fact]
    public async Task PromotedRootSharedOption_RootRun_BindsReusedRootOption()
    {
        var root = new PromotedRootSharedModeCommand();
        var builder = CreateBuilder()
            .AddCommand(root)
            .AddCommand(new RootSharedAlphaCommand())
            .AddCommand(new RootSharedBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["--mode", "ROOT_VALUE"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("rootsame root mode=ROOT_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Equal("ROOT_VALUE", root.Mode);
    }

    [Theory]
    [InlineData("--mode")]
    [InlineData("-m")]
    public async Task PromotedRootDivergentOption_RootRun_BindsRootLocal(string token)
    {
        var root = new PromotedRootModeCommand();
        var alpha = new RootGroupAlphaCommand();
        var builder = CreateBuilder()
            .AddCommand(root)
            .AddCommand(alpha)
            .AddCommand(new RootGroupBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, [token, "ROOT_ONLY"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("root mode=ROOT_ONLY", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Equal("ROOT_ONLY", root.Mode);
        Assert.Null(alpha.Mode);
    }

    [Fact]
    public async Task PromotedRootSharedOption_PreChildAtGrouping_BindsLeaf()
    {
        var root = new PromotedRootSharedModeCommand();
        var alpha = new RootSharedAlphaCommand();
        var builder = CreateBuilder()
            .AddCommand(root)
            .AddCommand(alpha)
            .AddCommand(new RootSharedBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["rootsame", "--mode", "LEAF_PRE", "alpha"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("rootsame alpha mode=LEAF_PRE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(root.Mode);
        Assert.Equal("LEAF_PRE", alpha.Mode);
    }

    [Theory]
    [InlineData("--mode")]
    [InlineData("-m")]
    public async Task PromotedRootDivergentOption_PreChildOntoLeaf_ReportsUnknownOption(string token)
    {
        var root = new PromotedRootModeCommand();
        var alpha = new RootGroupAlphaCommand();
        var builder = CreateBuilder()
            .AddCommand(root)
            .AddCommand(alpha)
            .AddCommand(new RootGroupBetaCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, [token, "ROOT_PRE", "rootgroup", "alpha"]);

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(output), $"Expected empty stdout but got: {output}");
        Assert.Contains($"Unknown option: {token}", error);
        Assert.DoesNotContain("ROOT_PRE", error);
        Assert.Contains($"Run '{ExecutableName} rootgroup alpha --help' for more information on specific command options.", error);
        Assert.Null(root.Mode);
        Assert.Null(alpha.Mode);
    }

    [Fact]
    public async Task NonPromotedSharedBase_ConcreteParentAndChild_PreChildBindsChild()
    {
        var parent = new ShareBaseParentCommand();
        var child = new ShareBaseChildCommand();
        var builder = CreateBuilder()
            .AddCommand(parent)
            .AddCommand(child)
            .AddCommand(new ShareBaseBlockCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["sharebase", "--sharedbase", "CHILD_VALUE", "child"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("sharebase child sharedbase=CHILD_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Null(parent.SharedBase);
        Assert.Equal("CHILD_VALUE", child.SharedBase);

        var (helpCode, helpOutput, helpError) = await RunCapturedAsync(
            CreateBuilder()
                .AddCommand(new ShareBaseParentCommand())
                .AddCommand(new ShareBaseChildCommand())
                .AddCommand(new ShareBaseBlockCommand()),
            ["--help"]);
        Assert.Equal(0, helpCode);
        Assert.DoesNotContain("--sharedbase", helpOutput);
        Assert.True(string.IsNullOrWhiteSpace(helpError), $"Expected empty stderr but got: {helpError}");
    }

    [Fact]
    public async Task NonPromotedSharedBase_AbstractGroupingAndLeaf_PreChildBindsLeaf()
    {
        var leaf = new AbstractShareLeafCommand();
        var builder = CreateBuilder()
            .AddCommand(leaf)
            .AddCommand(new AbstractShareBlockCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["abstractshare", "--sharedgroup", "LEAF_VALUE", "leaf"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("abstractshare leaf sharedgroup=LEAF_VALUE", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
        Assert.Equal("LEAF_VALUE", leaf.SharedGroup);

        var (helpCode, helpOutput, helpError) = await RunCapturedAsync(
            CreateBuilder()
                .AddCommand(new AbstractShareLeafCommand())
                .AddCommand(new AbstractShareBlockCommand()),
            ["--help"]);
        Assert.Equal(0, helpCode);
        Assert.DoesNotContain("--sharedgroup", helpOutput);
        Assert.True(string.IsNullOrWhiteSpace(helpError), $"Expected empty stderr but got: {helpError}");
    }

    [Fact]
    public async Task BuiltInHelp_GlobalAndLeafHelpStillRender()
    {
        var builder = CreateBuilder()
            .AddCommand(new FilterParentCommand())
            .AddCommand(new FilterApplyCommand());

        var global = await RunCapturedAsync(builder, ["--help"]);
        Assert.Equal(0, global.ExitCode);
        Assert.Contains("COMMANDS:", global.Output);
        Assert.Contains("GLOBAL OPTIONS:", global.Output);
        Assert.True(string.IsNullOrWhiteSpace(global.Error), $"Expected empty stderr but got: {global.Error}");

        var leaf = await RunCapturedAsync(CreateBuilder().AddCommand(new FilterParentCommand()).AddCommand(new FilterApplyCommand()), ["filter", "apply", "--help"]);
        Assert.Equal(0, leaf.ExitCode);
        Assert.Contains("--pattern", leaf.Output);
        Assert.True(string.IsNullOrWhiteSpace(leaf.Error), $"Expected empty stderr but got: {leaf.Error}");

        var parent = await RunCapturedAsync(CreateBuilder().AddCommand(new FilterParentCommand()).AddCommand(new FilterApplyCommand()), ["filter", "--help"]);
        Assert.Equal(0, parent.ExitCode);
        Assert.Contains("--pattern", parent.Output);
        Assert.True(string.IsNullOrWhiteSpace(parent.Error), $"Expected empty stderr but got: {parent.Error}");
    }

    [Fact]
    public async Task BuiltInVersion_StillPrintsConfiguredVersion()
    {
        var builder = CreateBuilder()
            .AddCommand(new FilterParentCommand())
            .AddCommand(new FilterApplyCommand());

        var (exitCode, output, error) = await RunCapturedAsync(builder, ["--version"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("9.9.9", output);
        Assert.True(string.IsNullOrWhiteSpace(error), $"Expected empty stderr but got: {error}");
    }

    private static ApplicationBuilder CreateBuilder()
    {
        return ApplicationBuilder.Create()
            .SetExecutableName(ExecutableName)
            .SetExecutableTitle("PreChild Identity Test")
            .SetExecutableDescription("Pre-child option identity verification CLI.")
            .SetExecutableVersion("9.9.9");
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
