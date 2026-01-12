using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Permission
{
    public class PostRole
    {
        public string Description { get; set; }
        public List<int> PermissionIds { get; set; }
    }
}
