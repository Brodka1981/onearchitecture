using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class CustomerCloud
    {
        public int CompanyID { get; set; }
        public string ExternalUserID { get; set; }
        public int RoleID { get; set; }
        public int UserID { get; set; }
        public string Username { get; set; }
        public CloudUserState Status { get; set; }
    }
}
