namespace Aruba.Business.ReadModel.CONNECTIVITY.Metrics
{
    public class FiberServiceMetricCsvRow
    {
        public int IDServizio { get; set; }
        public string Provider { get; set; }
        public string IDRisorsa { get; set; }
        public string WorkOrder { get; set; }
        public string DataOrdineAruba { get; set; }
        public string DataDecorrenzaAruba { get; set; }
        public string DataCompletamentoAruba { get; set; }
        public string DataDecorrenzaProvider { get; set; }
        public string DataCompletamentoProvider { get; set; }
        public string DataCompletamentoConcordata { get; set; }
        public string SLAProvider { get; set; }
        public string SLAAruba { get; set; }
        public string Zona { get; set; }
        public string DurataAttivazione { get; set; }
        public string PerformanceProvider { get; set; }
        public string PerformanceNetta { get; set; }
        public string RitardoSospensioneCausaProvider { get; set; }
        public string RitardoSospensioneCausaOLO { get; set; }
        public string RitardoCambioDACOLO { get; set; }
    }
}
