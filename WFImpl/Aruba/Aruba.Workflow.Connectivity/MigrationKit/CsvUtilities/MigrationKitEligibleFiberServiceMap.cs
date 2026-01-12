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
    public class MigrationKitEligibleFiberServiceMap : ClassMap<MigrationKitEligibleFiberServiceCsvRow>
    {
        public MigrationKitEligibleFiberServiceMap()
        {
            AutoMap(Shared.CsvParserCulture);

            //Map(m => m.ProviderId);
            //Map(m => m.OrderId);
            //Map(m => m.ServiceId);
            //Map(m => m.Region);
        }
    }
}
