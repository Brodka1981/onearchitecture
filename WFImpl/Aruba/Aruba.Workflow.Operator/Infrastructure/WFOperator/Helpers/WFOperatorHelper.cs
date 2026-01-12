using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using System.Configuration;

namespace Aruba.Workflow.Operator.Infrastructure.WFOperator.Helpers
{
    public class WFOperatorHelper
    {
        public static void SetCerberoUserEnableStatus(string clientIP, string username, bool enabled)
        {
            var serviceManager = new ServiceManager();
            var client = serviceManager.GetCerberoSecService();
            var result = client.SetUserEnableStatusAruba(new ServiceReferences.CerberoSecService.SetUserEnableStatusRequest
            {
                Authorization = new ServiceReferences.CerberoSecService.CerberoAuthorization
                {
                    CerberoUsr = ConfigurationManager.AppSettings["CerberoSecUserName"],
                    CerberoKey = ConfigurationManager.AppSettings["CerberoSecUserPassword"]
                },
                UserName = username,
                Enabled = enabled,
                IPRequest = clientIP
            });

            if (!result.ResponseResult.Success)
            {
                throw new WorkflowOperationException(enabled ? MessageCodesOperator.ERR_OPERATOR_ENABLE_CERBERO_LOGIN_FAILED : MessageCodesOperator.ERR_OPERATOR_DISABLE_CERBERO_LOGIN_FAILED)
                {
                    SystemException = new Exception(string.Format("SetUserEnableStatusAruba failed {0}", result.ResponseResult.Result))
                };
            }
            }
    }
}
