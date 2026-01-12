using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Operator
{
    public class PutOperatorRoles
    {
        public int UserId { get; set; }
        public List<int> RoleIds { get; set; }
    }
}
