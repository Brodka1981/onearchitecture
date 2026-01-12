using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class AddCloudUserResult
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public int CompanyID { get; set; }
        public string CompanyPrefixCode { get; set; }
        public int? ParentCompanyID { get; set; }
        public string ParentCompanyPrefixCode { get; set; }
    }
}
