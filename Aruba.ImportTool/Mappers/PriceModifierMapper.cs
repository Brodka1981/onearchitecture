using System;
using System.Collections.Generic;
using Aruba.ImportTool.Models;

namespace Aruba.ImportTool.Mappers
{
    public class PriceModifierMapper
    {
        public List<ImportCustomPriceModifier> MapPriceModifiers(List<ImportCustomPriceModifier> customPriceModifiers)
        {
            customPriceModifiers.ForEach(priceModifier =>
            {
                if (!String.IsNullOrWhiteSpace(priceModifier.Modifier))
                {
                    priceModifier.Modifier = String.Format("Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.{0}Modifier", priceModifier.Modifier);
                }
            });

            return customPriceModifiers;
        }
    }
}