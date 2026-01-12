using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud.SetFlexibleContractOperations
{
    public class OP02_InsertUpdate_CloudUserCreation : InsertUpdate_StepBase
    {
        ServiceReferences.ServiceManager ServiceManager;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        protected override int ErrorCode { get { return 501; } }

        public OP02_InsertUpdate_CloudUserCreation(DTO.SetFlexibleContract_InsertUpdateContext parameter)
            : base(parameter)
        { }

        protected override void RunStep()
        {
            ServiceManager = new ServiceReferences.ServiceManager();
            
            using (var wsAdmin = ServiceManager.GetWsAdminService())
            {
                var getUserResult = wsAdmin.GetUsersByUserExternalId(Context.Request.businessPartner?.@ref?.commercialContract?.login);
                if (!getUserResult.Success)
                    throw new Exception(getUserResult.ResultMessage);

                var technoCloudRM = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                if (getUserResult.Value?.Any() == true)
                {
                    Context.CloudUser = getUserResult.Value
                        .Select(u => new DTO.SetFlexibleContract_CloudUser(u))
                        .First();
                    if(Context.Request.priceListType != null)
                    {
                        var priceListId = GetPricelistId(technoCloudRM, wsAdmin);
                        var updateUserResult = wsAdmin.UpdateUser(new ServiceReferences.WsAdminService.UserData() 
                        {
                            UserId = Context.CloudUser.UserId,
                            UserExternalId = Context.Request.businessPartner?.@ref?.commercialContract?.login,
                            PriceListId = priceListId
                        });
                        if (!updateUserResult.Success)
                            throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_CANNOT_UPDATE_USER_PRICELIST.AddPar(Context.CloudUser.UserId));
                    }
                }
                else
                {
                    var companySettings = technoCloudRM.GetCloudCompanySettings(Context.ARECompanyId);

                    var createUserResult =
                        wsAdmin.CreateUser(new ServiceReferences.WsAdminService.NewUser
                        {
                            CompanyCode = Context.ARECompanyId,
                            CurrencyCode = "EUR",
                            PricelistId = GetPricelistId(technoCloudRM, wsAdmin),
                            OverdraftLimit = 0,
                            ThresholdCredit = companySettings.SmsCreditThresholdEUR,
                            Role = ServiceReferences.WsAdminService.Roles.User,
                            UserExternalId = Context.Login.Login,
                            Language = null
                        });

                    if (!createUserResult.Success)
                        throw new Exception(createUserResult.ResultMessage);

                    Context.CloudUser = new DTO.SetFlexibleContract_CloudUser(createUserResult.Value, Context.ARECompanyId);
                }
            }
          
        }

        private int? GetPricelistId(TECHNO_CLOUD_ReadModelInterface technoCloudRM, ServiceReferences.WsAdminService.WsAdminClient wsAdmin)
        {
            if (Context.Request.priceListType != null)
            {
                var priceListType = technoCloudRM.GetPricelistTypeBySAPCode(Context.Request.priceListType);
                if(priceListType != null)
                {
                    var companyPriceList = wsAdmin.GetCompanyRelatedPricelist(ServiceReferences.WsAdminService.AdminCompanyPriceListRelationType.UserDefaultPriceList,
                        ServiceReferences.WsAdminService.AdminPriceListStatus.Active,
                        null,
                        Context.ARECompanyId);
                    return companyPriceList?.Value?.FirstOrDefault(cpl => cpl.PriceListName == priceListType.PricelistName)?.PriceListId;
                }
            }

            return null;           
        }


        public override void Reverse()
        { }
    }
}
