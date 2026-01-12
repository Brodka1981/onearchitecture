using Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;
using CsvHelper.Configuration;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.CsvUtilities
{
    public class PassiveInvoiceInvoiceItemMap : ClassMap<PassiveInvoiceItemMapCsvRow>
    {
        public PassiveInvoiceInvoiceItemMap()
        {
            AutoMap(Shared.CsvParserCulture);
        }
    }
}
