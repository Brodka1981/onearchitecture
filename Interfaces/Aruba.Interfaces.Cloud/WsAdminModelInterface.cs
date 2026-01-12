using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReadModels = Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using Aruba.MessageBrokerSystem.Entities;
using Aruba;

namespace Aruba.Interfaces.Cloud
{
    public class WsAdminModelInterface
    {
        /// <summary>
        /// Creates a customer user
        /// </summary>
        /// <param name="arubaLogin"></param>
        /// <param name="companyCode"></param>
        /// <param name="credit"></param>
        /// <param name="currency"></param>
        /// <param name="email"></param>
        /// <param name="notify"></param>
        /// <returns></returns>
        public ReadModels.CloudUser CreateCloudCustomerUser(string arubaLogin, int companyCode, int credit, string currency, bool notify, string email)
        {
            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                return CreateCloudCustomerUser(wsAdminService, arubaLogin, companyCode, credit, currency, notify, email);
            }
        }

        /// <summary>
        /// Creates a customer user by a given instance of WsAdmin service
        /// </summary>
        /// <param name="wsAdminService"></param>
        /// <param name="arubaLogin"></param>
        /// <param name="companyCode"></param>
        /// <param name="credit"></param>
        /// <param name="currency"></param>
        /// <param name="email"></param>
        /// <param name="notify"></param>
        /// <returns></returns>
        public ReadModels.CloudUser CreateCloudCustomerUser(ServiceReferences.WsAdminService.WsAdminClient wsAdminService, string arubaLogin, int companyCode, int credit, string currency, bool notify = false, string email = null)
        {
            var requestResult = wsAdminService.CreateUser(new ServiceReferences.WsAdminService.NewUser
            {
                UserExternalId = arubaLogin,
                CompanyCode = companyCode,
                CurrencyCode = currency,
                Role = ServiceReferences.WsAdminService.Roles.User,
                ThresholdCredit = credit,
                Email = email,
                ToNotify = notify
            }); 

            if (requestResult.Success)
            {
                var user = requestResult.Value;
                return new ReadModels.CloudUser {
                    ID = user.UserId,
                    Username = user.Username,
                    Password = user.Password,
                    CompanyID = companyCode //Not returned by service but set for convenience
                };
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_CREATE_CUSTOMER_USER.AddPar(arubaLogin, requestResult.ResultMessage));
        }

 
    }
}
