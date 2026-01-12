using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.AUTH
{
    public class UserRole
    {
        public int UserRoleID { get; set; }
		public string Username { get; set; }
		public int RoleID { get; set; }
        public string RoleName { get; set; }
        public int UserId { get; set; }
    }
}
