using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPSetOffice365ServicesAsDeleted : OperationBase<SetOffice365ServicesAsDeletedRequest, SetOffice365ServicesAsDeletedResult, NullWorkflowOperationValidator<SetOffice365ServicesAsDeletedRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPSetOffice365ServicesAsDeleted(SetOffice365ServicesAsDeletedRequest parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
                int? expirationDaysDelay = null;
                int _gracePeriod;
                if (int.TryParse(ConfigurationManager.AppSettings.Get("Office365GracePeriod"), out _gracePeriod))
                    expirationDaysDelay = _gracePeriod;

                delivery_ModelInterface.SetOffice365ServiceDeleted(expirationDaysDelay);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_SET_OFFICE365_DELETED, e);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
