using System.Text;
using System.Threading.Tasks;
using Aruba.Common.Extensions.DTO;

namespace Aruba.Common.Extensions
{
    /// <summary>
    /// Modify price for ordered products.
    /// </summary>
    public interface ICustomPriceModifier
    {
        PriceModifierOutput Apply(PriceModifierInput input);
        void ApplyOnServerDetails(DTO.ServerDetailsPriceModifierInput input);
    }
}
