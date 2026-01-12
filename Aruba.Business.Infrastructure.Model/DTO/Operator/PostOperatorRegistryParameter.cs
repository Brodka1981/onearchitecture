using System;
using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Operator
{
    public class PostOperatorRegistryParameter
    {
        public string Username { get; set; }
        public int SubjectId { get; set; }
        public List<int> RoleIds { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public bool IsNew { get; set; }
        public int? UserId { get; set; }
        public bool AlreadyExistsOnCerbero { get; set; }

        public PostOperatorRegistryParameter()
        { }
    }
}
