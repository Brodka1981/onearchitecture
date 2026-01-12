namespace Aruba.Business.DTO
{
    public class CloudUserContacts
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public int? CloudCompanyId { get; set; }
    }
}
