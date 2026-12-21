using Microsoft.Extensions.Logging;
using Serilog.Events;
using System;

namespace Soenneker.Extensions.Serilog.LogEventLevels;

/// <summary>
/// A collection of helpful Serilog LogEventLevel extension methods
/// </summary>
public static class LogEventLevelsExtension
{
    /// <summary>
    /// Converts a <see cref="LogEventLevel"/> value to the equivalent <see cref="LogLevel"/> used by Microsoft logging.
    /// </summary>
    /// <param name="value">The <see cref="LogEventLevel"/> to convert.</param>
    /// <returns>
    /// A <see cref="LogLevel"/> equivalent to the given <see cref="LogEventLevel"/>.
    /// Returns <see cref="LogLevel.None"/> if the input value is unrecognized.
    /// </returns>
    public static LogLevel ToMicrosoftLogLevel(this LogEventLevel value)
    {
        // Both enums assign 0 through 5 in ascending severity order.
        return (uint)value <= (uint)LogEventLevel.Fatal ? (LogLevel)value : LogLevel.None;
    }

    /// <summary>
    /// Returns a four-character prefix for a defined Serilog level.
    /// </summary>
    /// <param name="level">The level to format.</param>
    /// <returns>The compact prefix, or the invariant uppercase enum representation for an undefined value.</returns>
    public static string ToShortLevelPrefix(this LogEventLevel level)
    {
        return level switch
        {
            LogEventLevel.Verbose => "VERB",
            LogEventLevel.Debug => "DBUG",
            LogEventLevel.Information => "INFO",
            LogEventLevel.Warning => "WARN",
            LogEventLevel.Error => "EROR", 
            LogEventLevel.Fatal => "FATL",
            _ => FormatUnknownLevel(level)
        };
    }

    private static string FormatUnknownLevel(LogEventLevel level)
    {
        // Undefined nonnegative levels have only decimal digits.
        if ((int)level >= 0 || System.Globalization.NumberFormatInfo.CurrentInfo.NegativeSign == "-")
            return ((int)level).ToString(System.Globalization.CultureInfo.InvariantCulture);

        Span<char> buffer = stackalloc char[32];
        if (!Enum.TryFormat(level, buffer, out int charsWritten))
            return string.Empty;

        Span<char> value = buffer[..charsWritten];
        for (var i = 0; i < value.Length; i++)
            value[i] = char.ToUpperInvariant(value[i]);

        return value.ToString();
    }
}
