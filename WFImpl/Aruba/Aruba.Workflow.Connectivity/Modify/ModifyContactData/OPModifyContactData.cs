using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.Business.DTO.CONNECTIVITY;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Connectivity.Modify.ModifyContactData
{
    public class OPUpdateContactData : OperationBase<Business.DTO.CONNECTIVITY.UpdateFiberServiceContactDataRequest, bool, NullWorkflowOperationValidator<UpdateFiberServiceContactDataRequest>>

    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        private DELIVERY_ModelInterface deliveryModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public override void Reverse()
        {
        }
        public OPUpdateContactData(UpdateFiberServiceContactDataRequest parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceID);

            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MIGRATIONCODE_SERVICE_NOT_FOUND.AddPar(Parameter.ServiceID));
                throw new Exception(string.Format("Service not found for id {0}", Parameter.ServiceID));
            }
            deliveryModelInterface.SetFiberServiceContactData(Parameter.ServiceID, Parameter.FirstName, Parameter.LastName, Parameter.PhoneNumber, Parameter.PhoneNumberCountryCode, Parameter.IpAddress??ClientIP, Parameter.Login??UserContext.UserName);
        }
    }
}
