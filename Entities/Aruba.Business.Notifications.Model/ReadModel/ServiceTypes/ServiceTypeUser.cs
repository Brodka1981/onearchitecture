using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class ServiceTypeUser
    {
        public int ServiceTypeUserID { get; set; }
        public string ServiceTypeCode { get; set; }
        public string Username { get; set; }
        public DateTime CreatedOnUTC { get; set; }
        public string CreatedBy { get; set; }
    }
}
