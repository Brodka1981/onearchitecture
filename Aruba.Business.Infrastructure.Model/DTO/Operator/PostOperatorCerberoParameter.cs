using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.DTO.Operator
{
    public class PostOperatorCerberoParameter
    {
        public string Username { get; set; }
        public SecureString CryptedPassword { get; set; }
        public int SubjectId { get; set; }
        public List<int> RoleIds { get; set; }

        public PostOperatorCerberoParameter()
        { }

        public PostOperatorCerberoParameter(PostOperatorInternal entity)
        {
            Username = entity.Username;
            CryptedPassword = entity.CryptedPassword;
            SubjectId = entity.SubjectId;
            RoleIds = entity.RoleIds;
        }
    }
}
