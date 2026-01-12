using Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Helpers;
using Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Models;
using CsvHelper.Configuration;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning.CsvUtilities
{
    public class OrderSendSuccessMap : ClassMap<OrderSendSuccessCsvRow>
    {
        public OrderSendSuccessMap()
        {
            AutoMap(Shared.CsvParserCulture);
        }
    }
}
