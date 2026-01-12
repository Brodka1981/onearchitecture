using Aruba.Business.ReadModel;
using Aruba.ServiceReferences.WsAdminService;
using System;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Business.DTO
{
    public class SetFlexibleContract_InsertUpdateContext
    {
        public SetFlexibleContractRequest Request { get; set; }

        public RM.SysIntDTO SysIntCallback { get; set; }
        public object CallbackResponse { get; set; }

        public RM.LoginInfo Login { get; set; }
        public SetFlexibleContract_CloudUser CloudUser { get; set; }
        public int? CloudComputingId { get; set; }
        public int? FlexibleContractId { get; set; }
        public int? OrderId { get; set; }
        public int ARUCompanyId { get; set; }
        public int ARECompanyId { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string xCorrelationId { get; set; }
        public string contractCode { get; set; }
        public string contractVersion { get; set; }
        public SetFlexibleContract_Anagrafica Anagrafica { get; set; }
    }

    public class SetFlexibleContract_CloudUser
    {
        public int CompanyId { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public SetFlexibleContract_CloudUser()
        { }

        public SetFlexibleContract_CloudUser(CreatedUser createdUser, int companyId)
        {
            UserId = createdUser.UserId;
            Username = createdUser.Username;
            Password = createdUser.Password;
            CompanyId = companyId;
        }

        public SetFlexibleContract_CloudUser(User user)
        {
            UserId = user.UserId;
            Username = user.Username;
            Password = string.Empty;
            CompanyId = user.CompanyId;
        }
    }

    public class SetFlexibleContract_Anagrafica
    {
        public string FirstName { get; set; }
        public string LastNameOrBusinessName { get; set; }

        public SetFlexibleContract_Anagrafica()
        { }

        public SetFlexibleContract_Anagrafica(CustomerInfoContactData anagraficaRecord)
        {
            if (anagraficaRecord != null)
            {
                FirstName = anagraficaRecord.FirstName;
                LastNameOrBusinessName = anagraficaRecord.LastName ?? anagraficaRecord.BusinessName;
            }
        }
    }
}
