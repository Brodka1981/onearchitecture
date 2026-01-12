using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Permission
{
    public class DeleteRoleInternal
    {
        public int RoleID { get; set; }

        public DeleteRoleInternal()
        { }

        public DeleteRoleInternal(DeleteRole entity)
        {
            RoleID = entity.RoleID;
        }
    }
}
