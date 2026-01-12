using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.Office365.Management
{
    public class OPSetOffice365ExpiredDate : OperationBase<SetOffice365ExpiredDateRequest, SetOffice365ExpiredDateResult, NullWorkflowOperationValidator<SetOffice365ExpiredDateRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPSetOffice365ExpiredDate(SetOffice365ExpiredDateRequest parameter) : base(parameter) { }


        public override void Run()
        {
            try
            {
                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
                var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                
                //get arubaDelivery.Office365Service.Duration
                var service = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(this.Parameter.ServiceID);

                if ((ServiceStatuses)service.ServiceStatusID == ServiceStatuses.ToBeActivated)
                {
                    var expiredDate = DateTime.UtcNow.AddMonths(service.Duration);
                    delivery_ModelInterface.SetOffice365ServiceAsExpired(this.Parameter.ServiceID, expiredDate);
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365_PROCESS_ORDER_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
