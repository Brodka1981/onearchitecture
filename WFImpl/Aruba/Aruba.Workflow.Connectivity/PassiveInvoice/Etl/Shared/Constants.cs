using System.Globalization;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared
{
    public static class Constants
    {
        public static CultureInfo ItalianCulture { get; } = CultureInfo.GetCultureInfo("it-IT");
        public static CultureInfo CurrentCulture { get; } = CultureInfo.CurrentCulture;
    }
}
