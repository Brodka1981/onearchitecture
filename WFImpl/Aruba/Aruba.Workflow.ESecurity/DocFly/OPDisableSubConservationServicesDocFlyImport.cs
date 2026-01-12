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
    public class OPDisableSubConservationServicesDocFlyImport : OperationBase<DTO.DisableSubConservationServicesDocFlyImportRequest, DTO.DisableSubConservationServicesDocFlyImportResponse, NullWorkflowOperationValidator<DTO.DisableSubConservationServicesDocFlyImportRequest>>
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

        public OPDisableSubConservationServicesDocFlyImport(DTO.DisableSubConservationServicesDocFlyImportRequest parameter, DELIVERY_ModelInterface deliveryModelInterface) : base (parameter)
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
            TECHNO_PEC_ReadModelInterface techno_pec_model = new TECHNO_PEC_ReadModelInterface(UserContext);

            var docFlyImport = deliveryReadOnly.GetConservationServicesDocFlyImportUser(Parameter.Username);

            if (docFlyImport == null)
            {
                throw new WorkflowOperationException(
                   MessageCodesESecurity.ERR_SUBCONS_CREATE_DOCFLY_IMPORT,
                   "Unable to retrive request for username: " + Parameter.Username);
            }

            if (docFlyImport.ServiceId.HasValue)
            {
                var orders = techno_pec_model.GetSubConservationOrders(docFlyImport.ServiceId.Value);
                if (orders.Any())
                {
                    throw new WorkflowOperationException(
                   MessageCodesESecurity.ERR_SUBCONS_DELETE_DOCFLY_IMPORT_EXIST_ORDER,
                   "Unable to remove request because exist active orders, id: "+ string.Join(",", orders.Select(x => x.IdOrdine).ToArray()));
                }
            }

            string errorMessage = "";
            if (!_deliveryModelInterface.DisableSubConservationServicesDocFlyImport(Parameter.Username, out errorMessage))
            {
                throw new WorkflowOperationException(
                   MessageCodesESecurity.ERR_SUBCONS_CREATE_DOCFLY_IMPORT,
                   errorMessage);
            }

            Result = new DTO.DisableSubConservationServicesDocFlyImportResponse()
            {

            };

        }
    }
}
