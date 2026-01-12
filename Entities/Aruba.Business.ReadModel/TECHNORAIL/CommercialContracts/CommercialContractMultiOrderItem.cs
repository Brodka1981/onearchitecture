using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractMultiOrderItem
    {
        public string MultiOrdersID { get; set; }
        public int? RequestSavingTypeId { get; set; }
        public int? ServicesItemsID { get; set; }
        public int? IDOrdine { get; set; }
        public int? IDItems { get; set; }
        public bool? FlagEvaso { get; set; }

    }
}
