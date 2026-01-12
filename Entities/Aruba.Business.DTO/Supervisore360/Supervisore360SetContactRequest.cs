using Newtonsoft.Json;

namespace Aruba.Business.DTO
{
    public class Supervisore360SetContactRequest
    {
        public string email { get; set; }
        //public string emailStatus { get; set; }
        //public DateTime emailOtpTs { get; set; }        
        public string mobileNumber { get; set; }
        //public string mobileStatus { get; set; }
        //public DateTime mobileOtpTs { get; set; }
        [JsonIgnore]
        public string userName { get; set; }
        public int userId { get; set; }
    }
}
