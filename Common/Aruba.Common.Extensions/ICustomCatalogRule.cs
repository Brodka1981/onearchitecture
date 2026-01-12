using Aruba.Common.Extensions.DTO;

namespace Aruba.Common.Extensions
{
    public interface ICustomCatalogRule
    {
        CatalogRuleOutput Apply(CatalogRuleInput input);
    }
}