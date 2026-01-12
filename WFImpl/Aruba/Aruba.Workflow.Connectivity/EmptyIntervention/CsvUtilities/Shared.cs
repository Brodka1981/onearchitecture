using System.Globalization;

namespace Aruba.Workflow.Connectivity.EmptyIntervention.CsvUtilities
{
    internal static class Shared
    {
        public static CultureInfo CsvParserCulture { get; } = CultureInfo.GetCultureInfo("it-IT");
    }
}
