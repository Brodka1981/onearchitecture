using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Permission
{
    public class PutOperationPermissionsInternal
    {
        public int OperationID { get; set; }
        public List<int> PermissionIds { get; set; }

        public PutOperationPermissionsInternal()
        { }

        public PutOperationPermissionsInternal(PutOperationPermissions entity)
        {
            OperationID = entity.OperationID;
            PermissionIds = entity.PermissionIds;
        }
    }
}
