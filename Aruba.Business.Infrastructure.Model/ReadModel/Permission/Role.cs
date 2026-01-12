using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.ReadModel.Permission
{
    public class Role
    {
        public int RoleID { get; set; }
        public string Description { get; set; }
        public bool UserDefined { get; set; }
    }
}
