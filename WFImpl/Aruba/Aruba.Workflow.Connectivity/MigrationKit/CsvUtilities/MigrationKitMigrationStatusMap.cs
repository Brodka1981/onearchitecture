using Aruba.Business.ReadModel.CONNECTIVITY.MigrationKit;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Connectivity.MigrationKit.CsvUtilities
{
    public class MigrationKitMigrationStatusMap : ClassMap<MigrationKitMigrationStatusCsvRow>
    {
        public MigrationKitMigrationStatusMap()
        {
            AutoMap(Shared.CsvParserCulture);

        }
    }
}
