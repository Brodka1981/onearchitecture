using Aruba.Business.ReadModel.CONNECTIVITY.Metrics;
using CsvHelper.Configuration;

namespace Aruba.Workflow.Connectivity.Metrics.CsvUtilities
{
    public class FiberServiceMetricCsvRowMap : ClassMap<FiberServiceMetricCsvRow>
    {
        public FiberServiceMetricCsvRowMap()
        {
            AutoMap(Shared.CsvParserCulture);
        }
    }
}
