using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud.SetFlexibleContractOperations
{
    public class OP06_InsertUpdate_SaveUserContacts : InsertUpdate_StepBase
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        protected override bool DoErrorCallback { get { return false; } }

        public OP06_InsertUpdate_SaveUserContacts(DTO.SetFlexibleContract_InsertUpdateContext parameter)
            : base(parameter)
        { }

        protected override void RunStep()
        {

            var serviceManager = new ServiceReferences.ServiceManager();

            using (var wsAdmin = serviceManager.GetWsAdminService())
            {
                var getContactsResponse = wsAdmin.GetUserContacts(Context.CloudUser.UserId);
                if (!getContactsResponse.Success)
                    throw new Exception(getContactsResponse.ResultMessage);

                if (!string.IsNullOrWhiteSpace(Context.Request.techContacts.email) && 
                        !getContactsResponse.Value.Any(c => 
                            c.ContactType == ServiceReferences.WsAdminService.AdminContactType.Email))
                {
                    var insertContactResult = wsAdmin.InsertUserContact(new ServiceReferences.WsAdminService.UserNewContact
                    {
                        UserID = Context.CloudUser.UserId,
                        ContactType = ServiceReferences.WsAdminService.AdminContactType.Email,
                        Value = Context.Request.techContacts.email
                    });
                    if (!insertContactResult.Success)
                        throw new Exception(insertContactResult.ResultMessage);
                }

                if (!string.IsNullOrWhiteSpace(Context.Request.techContacts?.phoneNo) &&
                    !getContactsResponse.Value.Any(c =>
                            c.ContactType == ServiceReferences.WsAdminService.AdminContactType.MobileNumber))
                {
                    var insertContactResult = wsAdmin.InsertUserContact(new ServiceReferences.WsAdminService.UserNewContact
                    {
                        UserID = Context.CloudUser.UserId,
                        ContactType = ServiceReferences.WsAdminService.AdminContactType.MobileNumber,
                        Value = Context.Request.techContacts?.phoneNo
                    });
                    if (!insertContactResult.Success)
                        throw new Exception(insertContactResult.ResultMessage);
                }
            }

            // Invio la Callback solo in caso di Update, per le Insert verrà fatta dall'Attivazione Contratto Flexible
            if (Context.Request.IsUpdate())
            {
                Context.SysIntCallback = new RM.SysIntDTO
                {
                    @ref = new RM.SysIntRef { id = Parameter.FlexibleContractId.HasValue ? Parameter.FlexibleContractId?.ToString() : Parameter.Request.@ref?.id },
                    login = Parameter.Request.businessPartner.@ref.commercialContract.login,
                    aru = Parameter.CloudUser?.Username,
                    registryId = Parameter.Request.businessPartner.@ref.commercialContract.id,
                    xCorrelationId = Parameter.Request.xCorrelationId,
                    contractCode = Parameter.Request.contractCode,
                    contractVersion = Parameter.Request.contractVersion,
                    validFrom = Parameter.Request.startsOn,
                    validTo = Parameter.Request.expiresOn,
                    error = new RM.SysIntError
                    {
                        code = "0",
                        description = null
                    }
                };

                ExecuteWorkflowAsync("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFSysIntCallback", Context.SysIntCallback);
            }
        }

        public override void Reverse()
        { }
    }
}
