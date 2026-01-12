using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.Model;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPCreateCustomerDocument : OperationBase<DTO.CreateCustomerDocumentRequestInternal, int, NullWorkflowOperationValidator<DTO.CreateCustomerDocumentRequestInternal>>
    {
        DELIVERY_ModelInterface deliveryModelInterface;

        public OPCreateCustomerDocument(DTO.CreateCustomerDocumentRequestInternal parameter) : base(parameter)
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

            try
            {
                DateTime processingDateTimeUtc = DateTime.UtcNow;
                deliveryModelInterface.BeginTransaction();
                var customerDocumentId = deliveryModelInterface.CreateCustomerDocument(Parameter, Parameter.Login, processingDateTimeUtc);

                if (Parameter.DocumentType != DTO.Enums.CustomerDocumentType.Voice)
                {
                    deliveryModelInterface.SetFiberServiceCustomerDocumentId(Parameter.ServiceId, customerDocumentId);
                    deliveryModelInterface.SetCustomerDocumentForService(customerDocumentId, Parameter.ServiceId, Parameter.ServiceType);
                }

                deliveryModelInterface.CommitTransaction();
                Result = customerDocumentId;
            }

            catch (Exception e)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_POST_FAILED)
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