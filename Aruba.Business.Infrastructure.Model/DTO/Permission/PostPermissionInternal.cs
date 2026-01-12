using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Permission
{
    public class PostPermissionInternal
    {
        public string Description { get; set; }
        public List<int> OperationIds { get; set; }

        public PostPermissionInternal()
        { }

        public PostPermissionInternal(PostPermission entity)
        {
            Description = entity.Description;
            OperationIds = entity.OperationIds;
        }
    }
}
