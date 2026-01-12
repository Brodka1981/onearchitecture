using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class LoggedUserInfo
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string Language { get; set; }
        public int? CloudCompanyId { get; set; }
        public int? ParentCloudCompanyId { get; set; }
    }
}
