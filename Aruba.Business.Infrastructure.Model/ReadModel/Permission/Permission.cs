using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.ReadModel.Permission
{
    public class Permission
    {
        public int PermissionID { get; set; }
        public string Description { get; set; }
        public bool UserDefined { get; set; }
    }
}
