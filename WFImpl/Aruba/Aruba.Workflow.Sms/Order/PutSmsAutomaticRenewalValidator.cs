using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Sms
{
    public class PutSmsAutomaticRenewalValidator : WorkflowOperationValidatorBase<DTO.SmsAutomaticRenewalInternal>
    {
        public override void Validate(DTO.SmsAutomaticRenewalInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesSms.VLD_PUT_SMS_AUTOMATIC_RENEWAL_REQUIRED);

            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
            if (body.Enable)
            {
                var packages = readModel.GetSmsAutoRenewPackage();
                if (packages == null || packages.Count == 0)
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_GET_AUTORENEW_PACKAGE);
                if (!packages.Exists(p => p.ArticleVariantId == body.IDVarianteArticolo) || !packages.Exists(p => p.Quantity == body.AutoRenewLimit))
                    throw new WorkflowOperationException(MessageCodesSms.VLD_PUT_SMS_AUTOMATIC_RENEWAL_PACKAGE_OR_QUANTITY_NOT_EXISTS);
            }
            //var hostTrendoo = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
            //var detail = readModel.GetCustomerSmsProfileDetails(hostTrendooRest, body.UserLogin, body.ServiceId, body.AddressIp);

            var trendooHost = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
            var trendooAdminUserName = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Username"];
            var trendooAdminPassword = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Password"];
            var detail = readModel.GetCustomerSmsProfileDetails(trendooHost, trendooAdminUserName, trendooAdminPassword, body.UserLogin, body.ServiceId, body.AddressIp);

            if (detail == null && !body.ForceDisableAutoRecharge)
                throw new WorkflowOperationException(MessageCodesSms.VLD_PUT_SMS_AUTOMATIC_RENEWAL_WRONG_OWNER);
        }
    }
}
