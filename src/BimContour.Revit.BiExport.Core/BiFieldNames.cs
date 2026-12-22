using System;
using System.Globalization;

namespace BimContour.Revit.BiExport.Core;

/// <summary>
///     Field names and value formatting shared by the Revit exporter and the BimContour BI
///     backend. BI positions address element properties with the same paths as the Tangl source,
///     for example <c>Pars.Объем</c>, <c>Pars['KS_Номер корпуса']</c> and
///     <c>Pars.Тип.Pars['Описание по классификатору']</c>.
/// </summary>
public static class BiFieldNames
{
    /// <summary>Prefix of an instance parameter: <c>Pars.Объем</c>.</summary>
    public const string InstancePrefix = "Pars";

    /// <summary>Prefix of a type parameter: <c>Pars.Тип.Pars.Толщина</c>.</summary>
    public const string TypePrefix = "Pars.Тип.Pars";

    /// <summary>Formats an instance parameter path. Simple names use a dot, the rest brackets.</summary>
    public static string ForInstance(string parameterName) => InstancePrefix + Suffix(parameterName);

    /// <summary>Formats a type parameter path. Simple names use a dot, the rest brackets.</summary>
    public static string ForType(string parameterName) => TypePrefix + Suffix(parameterName);

    /// <summary>
    ///     Appends one parameter name to an existing path. Used for nested object parameters:
    ///     <c>Append("Pars.Тип.Pars.Профиль.Pars", "KS_Периметр")</c> gives
    ///     <c>Pars.Тип.Pars.Профиль.Pars.KS_Периметр</c>.
    /// </summary>
    public static string Append(string parentPath, string parameterName) => parentPath + Suffix(parameterName);

    /// <summary>
    ///     Formats a double for the JSON row. BI accepts numeric strings (Tangl returns every
    ///     parameter value as a string); the invariant format keeps formulas independent of the
    ///     Revit UI language and regional settings.
    /// </summary>
    public static string FormatNumber(double value) =>
        value.ToString("G15", CultureInfo.InvariantCulture);

    private static string Suffix(string parameterName)
    {
        var name = (parameterName ?? string.Empty).Trim();
        if (IsIdentifier(name)) return "." + name;

        // The BI path parser understands both quote styles inside brackets. Pick the one that
        // does not occur in the Revit parameter name.
        var quote = name.IndexOf("'", StringComparison.Ordinal) < 0 ? "'" : "\"";
        return "[" + quote + name + quote + "]";
    }

    private static bool IsIdentifier(string name)
    {
        if (name.Length == 0) return false;
        if (!(char.IsLetter(name[0]) || name[0] == '_')) return false;

        foreach (var symbol in name)
        {
            if (!(char.IsLetterOrDigit(symbol) || symbol == '_')) return false;
        }

        return true;
    }
}
