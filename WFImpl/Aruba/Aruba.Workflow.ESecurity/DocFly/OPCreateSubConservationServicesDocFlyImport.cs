using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO.ESecurity.DocFly;

namespace Aruba.Workflow.ESecurity.DocFly
{
    public class OPCreateSubConservationServicesDocFlyImport : OperationBase<DTO.CreateSubConservationServicesDocFlyImportRequest, DTO.CreateSubConservationServicesDocFlyImportResponse, NullWorkflowOperationValidator<DTO.CreateSubConservationServicesDocFlyImportRequest>>
    {
        DELIVERY_ModelInterface _deliveryModelInterface;

        public override bool CanRetry
        {
            get
            {
                return true;
            }
        }

        public override bool CanReverse
        {
            get
            {
                return true;
            }
        }

        public OPCreateSubConservationServicesDocFlyImport(DTO.CreateSubConservationServicesDocFlyImportRequest parameter, DELIVERY_ModelInterface deliveryModelInterface) : base (parameter)
        {
            _deliveryModelInterface = deliveryModelInterface;
        }

        public override void Reverse()
        {
            _deliveryModelInterface.RollbackTransaction();
        }

        public override void Run()
        {
          
            DELIVERY_ReadModelInterface deliveryReadOnly = new DELIVERY_ReadModelInterface(UserContext);

            string errorMessage = "";
            if (!_deliveryModelInterface.CreateSubConservationServicesDocFlyImport(Parameter.Username, Parameter.ExpireDate, Parameter.Email, out errorMessage))
            {
                throw new WorkflowOperationException(
                   MessageCodesESecurity.ERR_SUBCONS_CREATE_DOCFLY_IMPORT,
                   errorMessage);
            }

            Result = new DTO.CreateSubConservationServicesDocFlyImportResponse()
            {
                
            };

        }
    }
}
