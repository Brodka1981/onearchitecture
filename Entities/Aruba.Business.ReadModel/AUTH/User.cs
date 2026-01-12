using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.AUTH
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public int CompanyId { get; set; }
        public int? SubjectId { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
    }
}
