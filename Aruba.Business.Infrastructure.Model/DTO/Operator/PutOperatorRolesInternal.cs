using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Operator
{
    public class PutOperatorRolesInternal
    {
        public int UserId { get; set; }
        public List<int> RoleIds { get; set; }

        public PutOperatorRolesInternal()
        { }

        public PutOperatorRolesInternal(PutOperatorRoles entity)
        {
            UserId = entity.UserId;
            RoleIds = entity.RoleIds;
        }
    }
}
