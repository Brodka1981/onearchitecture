using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Permission
{
    public class PutPermission
    {
        public int PermissionID { get; set; }
        public string Description { get; set; }
        public List<int> OperationIds { get; set; }
    }
}
