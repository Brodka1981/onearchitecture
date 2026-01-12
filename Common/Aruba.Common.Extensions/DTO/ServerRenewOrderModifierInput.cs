using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel;

namespace Aruba.Common.Extensions.DTO
{
    public class ServerRenewOrderModifierInput : BaseInput
    {
        public ServerRenewOrderModifierInput()
        {
            PriceListElements = new List<PriceListElement>();
            OldServerDetail = new List<Business.ReadModel.ServerDetailsInfoElement>();
            NumberOfSkipDaysBeforeEndOfMonth = 1;
            OrderedProducts = new List<Product>();
        }

        /// <summary>
        /// In general, if there is 2 days before end of month, than old order shoud not be recelculeted for that month.
        /// Default value for this property is 1, change if necessary.
        /// </summary>
        public int NumberOfSkipDaysBeforeEndOfMonth { get; set; }

        public List<Business.ReadModel.ServerDetailsInfoElement> OldServerDetail { get; set; }

        /// <summary>
        /// Price details of each product.
        /// </summary>
        public List<PriceListElement> PriceListElements { get; set; }
    }
}
