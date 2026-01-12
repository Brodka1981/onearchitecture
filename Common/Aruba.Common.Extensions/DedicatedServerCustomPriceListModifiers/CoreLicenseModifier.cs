using System;

namespace Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers
{
    public class CoreLicenseModifier : BaseLicenseModifier
    {
        private const string NUM_CORE_CODE = "NUM_CORE";

        protected override string GetProductFeatureCode()
        {
            return NUM_CORE_CODE;
        }
    }
}