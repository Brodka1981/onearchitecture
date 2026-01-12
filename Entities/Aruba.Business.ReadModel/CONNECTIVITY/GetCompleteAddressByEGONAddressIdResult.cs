using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.CONNECTIVITY
{
    public class GetCompleteAddressByEGONAddressIdResult
    {
        public int CityIstatCode { get; set; }
        public string CityName { get; set; }
        public string AddressPlaceName { get; set; }
        public string AddressName { get; set; }
        public string AddressNumber { get; set; }
        public string AddressCompleteName { get; set; }
        public string BuildingId { get; set; }
        public int? NumDaysSLA { get; set; }
        public int AreaId { get; set; }
        public string AreaCode { get; set; }
        public string POP { get; set; }
    }
}
