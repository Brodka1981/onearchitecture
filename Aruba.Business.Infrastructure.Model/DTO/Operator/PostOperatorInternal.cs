using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Operator
{
    public class PostOperatorInternal
    {
        public string Username { get; set; }
        public SecureString CryptedPassword { get; set; }
        public int SubjectId { get; set; }
        public List<int> RoleIds { get; set; }

        public PostOperatorInternal()
        { }

        public PostOperatorInternal(PostOperator entity)
        {
            Username = entity.Username;
            CryptedPassword = new SecureString(entity.Password);
            SubjectId = entity.SubjectId;
            RoleIds = entity.RoleIds;
        }
    }
}
