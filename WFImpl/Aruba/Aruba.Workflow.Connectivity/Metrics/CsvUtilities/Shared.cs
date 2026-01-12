using System.Globalization;

namespace Aruba.Workflow.Connectivity.Metrics.CsvUtilities
{
    internal static class Shared
    {
        public static CultureInfo CsvParserCulture { get; } = CultureInfo.GetCultureInfo("it-IT");
    }
}
