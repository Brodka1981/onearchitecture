using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    public class OPUpdateCustomerDocument : OperationBase<DTO.UpdateCustomerDocumentRequestInternal, bool, NullWorkflowOperationValidator<DTO.UpdateCustomerDocumentRequestInternal>>
    {
        DELIVERY_ModelInterface deliveryModelInterface;
        CONNECTIVITY_ReadModelInterface connectivityReadModelInterface;
        DELIVERY_ReadModelInterface deliveryReadModelInterface;
        public OPUpdateCustomerDocument(DTO.UpdateCustomerDocumentRequestInternal parameter) : base(parameter)
        {
        }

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

        public override void Run()
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            connectivityReadModelInterface = new CONNECTIVITY_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                        
            try
            {
                DateTime processingDateTimeUtc = DateTime.UtcNow;
                deliveryModelInterface.BeginTransaction();
                deliveryModelInterface.UpdateCustomerDocument(Parameter, Parameter.Login, processingDateTimeUtc);

                deliveryModelInterface.SetFiberServiceCustomerDocumentId(Parameter.ServiceId, Parameter.CustomerDocumentId);
                deliveryModelInterface.SetCustomerDocumentForService(Parameter.CustomerDocumentId, Parameter.ServiceId, Parameter.ServiceType);

                deliveryModelInterface.CommitTransaction();
                Result = true;

            }

            catch (Exception e)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_UPDATE_FAILED)
                {
                    SystemException = e
                };
            }
        }       

        public override void Reverse()
        {
        }
    }
}
