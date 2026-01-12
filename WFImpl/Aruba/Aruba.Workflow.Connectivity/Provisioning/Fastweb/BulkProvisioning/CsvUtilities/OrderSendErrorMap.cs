using Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Helpers;
using Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Models;
using CsvHelper.Configuration;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning.CsvUtilities
{
    public class OrderSendErrorMap : ClassMap<OrderSendErrorCsvRow>
    {
        public OrderSendErrorMap()
        {
            AutoMap(Shared.CsvParserCulture);
        }
    }
}
