using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Connectivity.AGCOM.CsvUtilities
{
    internal static class Shared
    {
        public static CultureInfo CsvParserCulture { get; } = CultureInfo.GetCultureInfo("it-IT");
    }
}
