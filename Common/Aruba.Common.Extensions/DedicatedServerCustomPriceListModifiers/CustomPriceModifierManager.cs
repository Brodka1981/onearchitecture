using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel;
using Aruba.Common.Extensions.DTO;

namespace Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers
{
    public class CustomPriceModifierManager
    {
        public PriceModifierOutput ApplyModifiers(PriceModifierInput input)
        {
            var results = new PriceModifierOutput();
            var groupedByType = input.ModifierRules.Where(rule => !string.IsNullOrEmpty(rule.CustomModifier)).GroupBy(g => g.CustomModifier);

            foreach (IGrouping<string, PriceModifierRule> modifierRules in groupedByType)
            {
                //each loop will use the same input object
                var modifierType = Type.GetType(modifierRules.Key);
                if (modifierType != null)
                {
                    var instance = (ICustomPriceModifier)Activator.CreateInstance(modifierType);
                    results = instance.Apply(input);//override results. Because price will be changed by reference in each loop, so we are using results from last loop.
                }
            }

            return results;
        }

        public void ApplyServerDetailsModifiers(ServerDetailsPriceModifierInput input)
        {
            var groupedByType = input.ModifierRules.Where(rule => !string.IsNullOrEmpty(rule.CustomModifier)).GroupBy(g => g.CustomModifier);

            foreach (IGrouping<string, PriceModifierRule> modifierRules in groupedByType)
            {
                //each loop will use the same input object
                var modifierType = Type.GetType(modifierRules.Key);
                if (modifierType != null)
                {
                    var instance = (ICustomPriceModifier)Activator.CreateInstance(modifierType);
                    instance.ApplyOnServerDetails(input);//override results. Because price will be changed by reference in each loop, so we are using results from last loop.
                }
            }
        }
    }
}
