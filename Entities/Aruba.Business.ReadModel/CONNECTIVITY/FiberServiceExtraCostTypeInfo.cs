namespace Aruba.Business.ReadModel
{
    public class FiberServiceExtraCostTypeInfo
    {
        public int ExtraCostTypeId { get; set; }
        public Enums.FiberServiceExtraCostType Type { get; set; }
        public string ProductCode { get; set; }
        public string ParentProductCode { get; set; }
        public int? ApplyDuration { get; set; }
        public bool IsAccountable { get; set; }
    }
}