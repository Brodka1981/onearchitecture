using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using RS;
using System;
using System.Configuration;

namespace Aruba.Workflow.Sms
{
    public class OPUpdateTrendooSubAccount : OperationBase<Subaccount, bool, NullWorkflowOperationValidator<Subaccount>>
    {
        private readonly string _trendooHostRest = ConfigurationManager.AppSettings["Trendoo_Host"];
        private readonly string _trendooAdminUserName = ConfigurationManager.AppSettings["Trendoo_Username"];
        private readonly string _trendooAdminPassword = ConfigurationManager.AppSettings["Trendoo_Password"];        

        public OPUpdateTrendooSubAccount(Subaccount parameter) : base(parameter) { }

        public override void Run()
        {
            if (string.IsNullOrEmpty(_trendooHostRest) || string.IsNullOrEmpty(_trendooAdminUserName) || string.IsNullOrEmpty(_trendooAdminPassword))
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_TRENDOO_NOTPROVIDED);
            }

            ISmsRestConnection trendooService = ServiceManager.GetTrendooRestClient(_trendooHostRest, _trendooAdminUserName, _trendooAdminPassword);
            Subaccount subAccount = trendooService.EditSubaccount(Parameter);

            Result = true;
        }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
