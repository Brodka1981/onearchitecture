namespace Aruba.Business.ReadModel
{
    public sealed class FlexibleContractInitialParameters
    {
        public int PaymentTypeID { get; set; }
        public decimal? Overdraft { get; set; }
        public bool? SysINTCallback { get; set; }
        public string xCorrelationId { get; set; }
        public string ContractVersion { get; set; }
    }
}
