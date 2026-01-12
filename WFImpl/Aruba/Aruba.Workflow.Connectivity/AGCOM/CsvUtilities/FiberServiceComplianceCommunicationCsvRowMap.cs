using Aruba.Business.ReadModel;
using CsvHelper.Configuration;

namespace Aruba.Workflow.Connectivity.AGCOM.CsvUtilities
{
    public class FiberServiceComplianceCommunicationCsvRowMap : ClassMap<FiberServiceComplianceCommunicationCsvRow>
    {
        public FiberServiceComplianceCommunicationCsvRowMap()
        {
            AutoMap(Shared.CsvParserCulture);
        }
    }
}
