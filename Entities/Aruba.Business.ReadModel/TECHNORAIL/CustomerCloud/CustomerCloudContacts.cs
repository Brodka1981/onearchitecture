using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class CustomerCloudContacts
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Cell { get; set; }
        public string Country { get; set; }
        public string UserExternalId { get; set; }
        public CloudUserState Status { get; set; }
        public string Language { get; set; }
        public int CompanyId { get; set; }
    }
}
