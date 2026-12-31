using System;
using System.Collections.Generic;
using System.Linq;

namespace ApplicationBuilderHelpers.CommandLineParser;

internal class ParseResult
{
    public SubCommandInfo TargetCommand { get; set; } = null!;
    public bool ShowHelp { get; set; }
    public bool ShowVersion { get; set; }
    public Dictionary<SubCommandOptionInfo, List<string>> OptionValues { get; set; } = [];
    public Dictionary<SubCommandArgumentInfo, List<string>> ArgumentValues { get; set; } = [];

    internal bool HelpTokenConsumed { get; set; }
    internal bool VersionSkippedOnPath { get; set; }

    internal HashSet<object> BareOptionOccurrences { get; } = [];

    /// <summary>Explicit valued occurrence counts per logical option. Flags and env fallback never count.</summary>
    internal Dictionary<object, int> ValuedOptionOccurrenceCounts { get; } = [];

    /// <summary>Adds an option value. Collections accumulate; scalars keep the last value. A later value clears the bare mark.</summary>
    internal void AddOptionValue(SubCommandOptionInfo option, string? value, bool isExplicit = true)
    {
        if (value != null)
        {
            var key = GetLogicalOptionKey(option);
            if (isExplicit && !option.IsFlag && !option.IsCollection)
            {
                if (ValuedOptionOccurrenceCounts.TryGetValue(key, out var count))
                    ValuedOptionOccurrenceCounts[key] = count + 1;
                else
                    ValuedOptionOccurrenceCounts[key] = 1;
            }

            if (!option.IsCollection)
            {
                foreach (var storedOption in OptionValues.Keys
                    .Where(o => Equals(GetLogicalOptionKey(o), key))
                    .ToList())
                {
                    OptionValues.Remove(storedOption);
                }
            }

            BareOptionOccurrences.Remove(key);
        }

        if (!OptionValues.ContainsKey(option))
            OptionValues[option] = [];

        if (value != null)
            OptionValues[option].Add(value);
        else if (!option.IsFlag)
            BareOptionOccurrences.Add(GetLogicalOptionKey(option));
    }

    internal static string GetCanonicalOptionKey(SubCommandOptionInfo option) =>
        option.LongName ?? option.ShortName?.ToString() ?? option.Property.Name;

    internal static object GetLogicalOptionKey(SubCommandOptionInfo option)
    {
        if (option.GlobalGroupToken is not null)
            return option.GlobalGroupToken;
        var property = option.Property;
        if (property is not null && property.DeclaringType is not null)
            return (property.DeclaringType, property.Name);
        return option;
    }

    internal bool TryGetMergedOptionValues(SubCommandOptionInfo option, out List<string> values)
    {
        var key = GetLogicalOptionKey(option);
        values = [];
        foreach (var (storedOption, storedValues) in OptionValues)
        {
            if (Equals(GetLogicalOptionKey(storedOption), key))
                values.AddRange(storedValues);
        }
        return values.Count != 0;
    }

    internal bool TryGetBindableTargetOption(object logicalKey, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out SubCommandOptionInfo option)
    {
        if (TargetCommand is not null)
        {
            foreach (var candidate in TargetCommand.BindableOptions)
            {
                if (Equals(GetLogicalOptionKey(candidate), logicalKey))
                {
                    option = candidate;
                    return true;
                }
            }
        }

        option = null!;
        return false;
    }
}
