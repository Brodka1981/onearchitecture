using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel;

namespace Aruba.Common.Extensions.DTO
{
    public class ServerRenewOrderModifierOutput
    {
        public ServerRenewOrderModifierOutput()
        {
            AdditionalCosts = new Dictionary<string, AdditionalCostInfo>();
        }

        /// <summary>
        /// Key - Product Code,     Value - additional cost
        /// Additional cost for one qty of product. This cost should be added to total cost for each product.
        /// </summary>
        public Dictionary<string, AdditionalCostInfo> AdditionalCosts { get; set; }


        public int AdditionalCostDuration { get; set; }

    }
}
