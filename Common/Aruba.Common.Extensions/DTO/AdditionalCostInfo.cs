namespace Aruba.Common.Extensions.DTO
{
    public class AdditionalCostInfo
    {
        public AdditionalCostInfo()
        {

        }

        public decimal AdditionalUnitCost { get; set; }

        public int NumberofUnits { get; set; }

        public bool SkipActivationPrice { get; set; }

        public bool IsRenew { get; set; }

        public override string ToString()
        {
            return string.Format("AdditionalUnitCost:{0} NumberofUnits:{1} SkipActivationPrice:{2} IsRenew:{3}", AdditionalUnitCost, NumberofUnits, SkipActivationPrice, IsRenew);
        }
    }
}