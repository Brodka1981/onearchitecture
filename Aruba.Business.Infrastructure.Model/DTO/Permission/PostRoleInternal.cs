using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Permission
{
    public class PostRoleInternal
    {
        public string Description { get; set; }
        public List<int> PermissionIds { get; set; }

        public PostRoleInternal()
        { }

        public PostRoleInternal(PostRole entity)
        {
            Description = entity.Description;
            PermissionIds = entity.PermissionIds;
        }
    }
}
