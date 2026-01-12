using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Supervisore360
{
    public class SupervisoreSetContactResponse
    {
        public Meta meta { get; set; }
        public Datas data { get; set; }
        public List<object> errors { get; set; }
    }
    public class Meta
    {
        public long timestamp { get; set; }
        public string apiversion { get; set; }
    }

    public class Datas
    {
        //[JsonIgnore]
        public int id { get; set; }
        public int userId { get; set; }
        public string email { get; set; }
        public string emailStatus { get; set; }
        public string mobileNumber { get; set; }
        public string mobileStatus { get; set; }
        public object emailOtpTs { get; set; }
        public object mobileOtpTs { get; set; }
        public Owner owner { get; set; }
    }

    public class Owner
    {
        public string email { get; set; }
        public string mobileNumber { get; set; }
    }
}
