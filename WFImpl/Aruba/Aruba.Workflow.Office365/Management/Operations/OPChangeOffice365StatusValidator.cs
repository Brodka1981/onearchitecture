using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using System;

namespace Aruba.Workflow.Office365.Management
{
    public class OPChangeOffice365StatusValidator : WorkflowOperationValidatorBase<ChangeOffice365Status>
    {
        private readonly DELIVERY_ReadModelInterface delivery_ReadModelInterface;

        public OPChangeOffice365StatusValidator()
        {
            this.delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Validate(ChangeOffice365Status body)
        {
            //CHECK SERVICE
            var service = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(body.ServiceID);
            if(service != null || service.ServiceID == default(int))
            {
                throw new ArgumentException("Service not found for service ID:" + body.ServiceID);
            }
        }
    }
}
