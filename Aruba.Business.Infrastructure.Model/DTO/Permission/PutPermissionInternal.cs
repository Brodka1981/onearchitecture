using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Permission
{
    public class PutPermissionInternal
    {
        public int PermissionID { get; set; }
        public string Description { get; set; }
        public List<int> OperationIds { get; set; }

        public PutPermissionInternal()
        { }

        public PutPermissionInternal(PutPermission entity)
        {
            PermissionID = entity.PermissionID;
            Description = entity.Description;
            OperationIds = entity.OperationIds;
        }
    }
}
