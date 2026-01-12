using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Helpers.NV3;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using CloudCoupon = Aruba.Business.DTO.CloudCoupon;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Cloud
{
    public class OpGenerateAndSendCoupon : OperationBase<List<PostCloudCouponRequestItemWfParam>, List<PostCloudCouponRequestItemWfParam>, NullWorkflowOperationValidator<List<PostCloudCouponRequestItemWfParam>>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OpGenerateAndSendCoupon(List<PostCloudCouponRequestItemWfParam> parameter) : base(parameter) { }

        public override void Run()
        {
            var technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var dalNotification = new ArubaNotificationReadDAL();
            var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
            var tecnoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            NotificationApiClient notificationApiClient = new NotificationApiClient(base.ClientIP);

            Result = new List<PostCloudCouponRequestItemWfParam>();

            // getting languages ids
            var languages = new Dictionary<string, int>();
            Parameter.Select(x => x.Language).Distinct().ToList().ForEach(lang =>
            {
                var langId = dalNotification.Context.GetLanguageId(lang).ToList();

                if (langId != null && langId.Any(x => x.HasValue))
                {
                    languages.Add(lang, langId.First(x => x.HasValue).Value);
                }
            });

            // getting company settings
            var companySettings = technoCloudReadModelInterface.GetCloudCompaniesSettings();

            if (Parameter.Any(x => x.ResultCode == "1"))
            {
                Parameter.Where(x => x.ResultCode == "1").ToList().ForEach(req =>
                {
                    var cloudCouponCode = KeyGenerator.GetRandomKey(10);

                    cloudModelInterface.InsertCloudCoupon(new CloudCoupon
                    {
                        Value = req.Amount,
                        Available = 1,
                        Code = cloudCouponCode,
                        FriendCode = "",
                        SentTo = req.MobileNumber,
                        Operator = req.Operator,
                        ValidForRenewing = false,
                        SentDate = DateTime.Now,
                        CloudCouponTypeID = null,
                        FriendCodeID = null
                    });

                    var compSettings = companySettings.Single(x => string.Equals(x.CompanyPrefixCode, req.RootCompanyPrefixCode, StringComparison.OrdinalIgnoreCase));

                    SendNotificationRequest requestSendNotification = new SendNotificationRequest(
                        NV3ServiceType.Cloud,
                        NV3NotificationType.SendVoucher,
                        req.Language ?? compSettings.CompanyDefaultLanguage);

                    requestSendNotification.AddRecipent(req.MobileNumber, Recipient.AddressTypes.Phone);
                    requestSendNotification.AddParameter("COMPANY_MAIN_WEBSITE", compSettings.CompanyMainWebSite);
                    requestSendNotification.AddParameter("VOUCHERCODE", cloudCouponCode);
                    requestSendNotification.AddParameter("VOUCHERVALUE", req.Amount.ToString());
                    requestSendNotification.AddAdditionalParams(UserContext.IDAnagraficaTechnorail, UserContext.CompanyID, null,
                        new
                        {
                            CompanyCode = UserContext.CompanyCode,
                            BrandCode = CompanyCode
                        });

                    ApiResult<SendNotificationResponse> apiResult = notificationApiClient.SendNotification(requestSendNotification);
                    apiResult.EnsureSuccess();
                    req.NotificationResult = apiResult.ResultSuccess?.Message;
                });

                // SAVING REQUESTS HISTORY
                cloudModelInterface.InsertCloudCouponRequests(Parameter.Where(x => x.ResultCode == "1").ToList());
            }



            // already sent case
            if (Parameter.Any(x => x.ResultCode == "2"))
            {
                Parameter.Where(x => x.ResultCode == "2").ToList().ForEach(req =>
                {

                    #region NV2 CouponAlreadySent
                    var compSettings = companySettings.Single(x => string.Equals(x.CompanyPrefixCode, req.RootCompanyPrefixCode, StringComparison.OrdinalIgnoreCase));


                    var recipients = new List<NTF.Recipient>()
                    {
                        new NTF.Recipient(req.EmailAddress, NTF.AddressTypes.Mail)
                    };

                    var parameters = new List<NTF.Parameter>()
                    {
                        new NTF.Parameter("COMPANY_MAIN_WEBSITE", companySettings.Single(x => string.Equals(x.CompanyPrefixCode, req.RootCompanyPrefixCode, StringComparison.OrdinalIgnoreCase)).CompanyMainWebSite),
                        new NTF.Parameter("P:LOGINVISIBLE", "display:none"),
                        new NTF.Parameter("P:COMPANY_MAIN_WEBSITE", companySettings.Single(x => string.Equals(x.CompanyPrefixCode, req.RootCompanyPrefixCode, StringComparison.OrdinalIgnoreCase)).CompanyMainWebSite),
                        new NTF.Parameter("NUMTELEFONO", req.MobileNumber),
                        new NTF.Parameter("TOTAL", req.Amount),
                    };

                    NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.CLOUD,
                    notificationType: NTF.NotificationTypes.CouponAlreadySent,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: !string.IsNullOrEmpty(req.Language) ? req.Language : compSettings.CompanyDefaultLanguage,
                    additionalInfo: new NTF.AdditionalInfo()
                    {
                        CompanyID = UserContext.CompanyID,
                    },
                    customInfo: new
                    {
                        CompanyCode = UserContext.CompanyCode,
                        BrandCode = CompanyCode
                    });
                    #endregion
                });

                // SAVING REQUESTS HISTORY
                cloudModelInterface.InsertCloudCouponRequests(Parameter.Where(x => x.ResultCode == "2").ToList());
            }


            // order already done
            if (Parameter.Any(x => x.ResultCode == "3"))
            {
                Parameter.Where(x => x.ResultCode == "3").ToList().ForEach(req =>
                {

                    #region NV2 CouponAlreadyExistingOrder
                    var compSettings = companySettings.Single(x => string.Equals(x.CompanyPrefixCode, req.RootCompanyPrefixCode, StringComparison.OrdinalIgnoreCase));


                    var recipients = new List<NTF.Recipient>()
                    {
                        new NTF.Recipient(req.EmailAddress, NTF.AddressTypes.Mail)
                    };

                    var parameters = new List<NTF.Parameter>()
                    {
                        new NTF.Parameter("COMPANY_MAIN_WEBSITE", companySettings.Single(x => string.Equals(x.CompanyPrefixCode, req.RootCompanyPrefixCode, StringComparison.OrdinalIgnoreCase)).CompanyMainWebSite),
                        new NTF.Parameter("P:COMPANY_MAIN_WEBSITE", companySettings.Single(x => string.Equals(x.CompanyPrefixCode, req.RootCompanyPrefixCode, StringComparison.OrdinalIgnoreCase)).CompanyMainWebSite),
                        new NTF.Parameter("P:LOGINVISIBLE", "display:none"),
                    };

                    NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.CLOUD,
                    notificationType: NTF.NotificationTypes.CouponAlreadyExistingOrder,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: !string.IsNullOrEmpty(req.Language) ? req.Language : compSettings.CompanyDefaultLanguage,
                    additionalInfo: new NTF.AdditionalInfo()
                    {
                        CompanyID = UserContext.CompanyID,
                    },
                    customInfo: new
                    {
                        CompanyCode = UserContext.CompanyCode,
                        BrandCode = CompanyCode
                    });
                    #endregion
                });

                // SAVING REQUESTS HISTORY
                cloudModelInterface.InsertCloudCouponRequests(Parameter.Where(x => x.ResultCode == "3").ToList());
            }

            Result = Parameter;

        }

        public override void Reverse()
        {

        }

    }
}
