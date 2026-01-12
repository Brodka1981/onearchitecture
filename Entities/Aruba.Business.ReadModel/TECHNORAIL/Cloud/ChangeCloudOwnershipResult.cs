using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ChangeCloudOwnershipResult
    {
        public int CompanyID { get; set; }
        public int UserID { get; set; }
        public string Username { get; set; }
    }
}
