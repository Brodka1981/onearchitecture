using Aruba.Business.ReadModel;
using CsvHelper.Configuration;

namespace Aruba.Workflow.Connectivity.EmptyIntervention.CsvUtilities
{
    public class FiberServiceEmptyInterventionPinCsvRowMap : ClassMap<FiberServiceEmptyInterventionPinCsvRow>
    {
        public FiberServiceEmptyInterventionPinCsvRowMap()
        {
            AutoMap(Shared.CsvParserCulture);
        }
    }
}
