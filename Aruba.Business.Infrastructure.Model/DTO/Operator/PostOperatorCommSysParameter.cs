using System;

namespace Aruba.Business.Infrastructure.Model.DTO.Operator
{
    public class PostOperatorCommSysParameter
    {
        public int? UserId { get; set; }
        public string Username { get; set; }
        public int SubjectId { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public bool IsNew { get; set; }

        public PostOperatorCommSysParameter()
        { }
    }
}
