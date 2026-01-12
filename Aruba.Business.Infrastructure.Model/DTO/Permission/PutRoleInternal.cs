using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Permission
{
    public class PutRoleInternal
    {
        public int RoleID { get; set; }
        public string Description { get; set; }
        public List<int> PermissionIds { get; set; }

        public PutRoleInternal()
        { }

        public PutRoleInternal(PutRole entity)
        {
            RoleID = entity.RoleID;
            Description = entity.Description;
            PermissionIds = entity.PermissionIds;
        }
    }
}
