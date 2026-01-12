using System;

namespace Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers
{
    public class CPULicenseModifier : BaseLicenseModifier
    {
        private const string NUM_CPU_CODE = "NUM_CPU";

        protected override string GetProductFeatureCode()
        {
            return NUM_CPU_CODE;
        }
    }
}