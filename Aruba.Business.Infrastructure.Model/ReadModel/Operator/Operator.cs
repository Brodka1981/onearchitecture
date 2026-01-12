using System;
using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.ReadModel.Operator
{
    public class Operator
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public int? SubjectId { get; set; }
        public int StatusId { get; set; }
        public int CompanyId { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime ModifyOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public bool UserDefined { get; set; }
        public List<OperatorRole> Roles { get; set; }
    }
}
