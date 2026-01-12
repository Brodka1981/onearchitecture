using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Operator
{
    public class PostOperator
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public int SubjectId { get; set; }
        public List<int> RoleIds { get; set; }
    }
}
