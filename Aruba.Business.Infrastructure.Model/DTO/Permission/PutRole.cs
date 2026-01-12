using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Permission
{
    public class PutRole
    {
        public int RoleID { get; set; }
        public string Description { get; set; }
        public List<int> PermissionIds { get; set; }
    }
}
