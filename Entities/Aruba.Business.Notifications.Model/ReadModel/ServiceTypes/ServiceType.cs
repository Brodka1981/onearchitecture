using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class ServiceType : ServiceTypeBase
    {
        public string Description { get; set; }
        public DateTime CreatedOnUTC { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUTC { get; set; }
        public string ModifiedBy { get; set; }
    }
}
