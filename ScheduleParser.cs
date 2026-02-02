using System;
using System.Linq;
using System.Text.RegularExpressions;

public static class ScheduleParser
{
    /// <summary>
    /// Extracts the last 3 or 4 digits before the literal "/results" in a schedule string.
    /// Examples:
    ///   "Scheduled.EndOfDay.fixings0130/results@20251231" => "0130"
    ///   "DSS.I.S.Ind.EodFx.1140z/results@20251231"      => "1140"
    ///   "ReutersToMdx/Plato.9.50/results@20251231"       => "950"
    /// </summary>
    public static string ExtractDigitsBeforeResults(string input)
    {
        var idx = input.IndexOf("/results", StringComparison.OrdinalIgnoreCase);
        if (idx < 0)
            return null;

        var before = input.Substring(0, idx);
        var digits = new string(before.Where(char.IsDigit).ToArray());

        if (digits.Length >= 4)
            return digits.Substring(digits.Length - 4);
        if (digits.Length >= 3)
            return digits.Substring(digits.Length - 3);

        return null;
    }
}
