namespace Aruba.Business.ReadModel
{
    public class FiberServiceAppliedExtraCost
    {
        public int ExtraCostTypeId { get; set; }
        public string ProductCode { get; set; }
        public int? ApplyDuration { get; set; }
        public bool IsCurrent { get; set; }
        public bool IsAccountable { get; set; }
        public int? AppliedDuration { get; set; }
    }
}