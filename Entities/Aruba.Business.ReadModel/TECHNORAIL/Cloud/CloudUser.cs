using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class CloudUser
    {
        public int ID { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public int? CompanyID { get; set; }

        public CloudUserStatus Status { get; set; }
    }
}
