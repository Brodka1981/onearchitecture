using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel;

namespace Aruba.Common.Extensions.DTO
{
    public class PriceModifierInput : BaseInput
    {
        public PriceModifierInput()
        {
            OrderedProducts = new List<Product>();
            PriceListElements = new List<PriceListElement>();
            ModifierRules = new List<PriceModifierRule>();
        }
       
        public List<PriceListElement> PriceListElements { get; set; }

        public List<PriceModifierRule> ModifierRules { get; set; }

        public PriceListInfo PriceList { get; set; }
    }

    public class ServerDetailsPriceModifierInput : PriceModifierInput
    {
        public ServerDetailsPriceModifierInput()
            : base()
        {

            ServerDetails = new List<ServerDetailsInfoElement>();
        }

        public List<ServerDetailsInfoElement> ServerDetails { get; set; }

    }
}
