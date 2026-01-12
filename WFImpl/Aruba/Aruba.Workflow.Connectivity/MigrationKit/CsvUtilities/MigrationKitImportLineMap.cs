using Aruba.Business.DTO.CONNECTIVITY.MigrationKit;
using CsvHelper.Configuration;
using System.Globalization;

namespace Aruba.Workflow.Connectivity.MigrationKit.CsvUtilities
{
    public class MigrationKitImportLineMap : ClassMap<MigrationKitImportLineCsvRow>
    {
        public MigrationKitImportLineMap()
        {
            AutoMap(Shared.CsvParserCulture);

            //Map(m => m.ServiceId);
        }
    }
}
