using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class UsernameRequestNotification
    {
        public string Email { get; set; }
        public List<string> Usernames { get; set; }
        public string RequestToken { get; set; }
        public int BrandID { get; set; }
    }
}
