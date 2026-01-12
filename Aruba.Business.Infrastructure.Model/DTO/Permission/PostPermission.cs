using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Permission
{
    public class PostPermission
    {
        public string Description { get; set; }
        public List<int> OperationIds { get; set; }
    }
}
