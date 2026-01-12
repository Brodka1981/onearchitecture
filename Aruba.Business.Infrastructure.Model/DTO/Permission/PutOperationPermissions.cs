using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Permission
{
    public class PutOperationPermissions
    {
        public int OperationID { get; set; }
        public List<int> PermissionIds { get; set; }
    }
}
