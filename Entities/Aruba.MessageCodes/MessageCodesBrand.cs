using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public static class MessageCodesBrand
    {
        public static MessageCode ERR_BRAND_GETALL_FAILED = new MessageCode("ERR_BRAND_GETALL_FAILED", "Error during get all Brands", MessageCode.enMessageType.Error);
        public static MessageCode ERR_BRAND_PRICELIST_DATA_NOT_VALID = new MessageCode("ERR_BRAND_PRICELIST_DATA_NOT_VALID", "Error: price list data not valid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_BRAND_UPDATEPRICELIST_FAILED = new MessageCode("ERR_BRAND_UPDATEPRICELIST_FAILED", "Error encountered while trying to update brand price list.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_BRAND_PRICELIST_DATA_REQUIRED = new MessageCode("VLD_BRAND_PRICELIST_DATA_REQUIRED", "Error: price list data required", MessageCode.enMessageType.Error);
    }
}
