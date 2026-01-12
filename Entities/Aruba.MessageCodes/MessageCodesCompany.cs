using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public static class MessageCodesCompany
    {
        public static MessageCode ERR_COMPANY_GETALL_FAILED = new MessageCode("ERR_COMPANY_GETALL_FAILED", "Error during get all Companies", MessageCode.enMessageType.Error);

        public static MessageCode ERR_COMPANYID_NOT_VALID = new MessageCode("ERR_COMPANYID_NOT_VALID", "CompanyID not valid", MessageCode.enMessageType.Error);

        public static MessageCode ERR_COMPANY_CERBERO_NOT_EXISTS = new MessageCode("ERR_COMPANY_CERBERO_NOT_EXISTS", "Cerbero company not exists", MessageCode.enMessageType.Error);

        
    }
}
