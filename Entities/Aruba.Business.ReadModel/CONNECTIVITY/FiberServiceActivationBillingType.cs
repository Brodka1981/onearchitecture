namespace Aruba.Business.ReadModel
{
    public class FiberServiceActivationBillingType
    {
        public int ActivationBillingTypeId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string MainProductCode { get; set; }
        public string ExtraProductCode { get; set; }
    }
}