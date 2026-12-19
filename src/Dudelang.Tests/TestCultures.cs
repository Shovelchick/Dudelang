using System.Globalization;

namespace Dudelang.Tests;

/// <summary>Runs code under a given culture, to prove that results don't depend on the machine's locale.</summary>
internal static class TestCultures
{
    public static TheoryData<string> All => ["", "de-DE", "fr-FR", "tr-TR"];

    public static void InCulture(string name, Action action)
    {
        var originalCulture = CultureInfo.CurrentCulture;
        var originalUiCulture = CultureInfo.CurrentUICulture;
        try
        {
            var culture = CultureInfo.GetCultureInfo(name);
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
            action();
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
            CultureInfo.CurrentUICulture = originalUiCulture;
        }
    }
}
