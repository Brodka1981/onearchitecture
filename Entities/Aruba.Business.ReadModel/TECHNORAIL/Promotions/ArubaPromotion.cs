using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{ 
    public class ArubaPromotion
    {
        public int PromotionID { get; set; }
        public string PromotionCode { get; set; }
        public string Description { get; set; }
        public int ServiceTypeID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

    }
}
