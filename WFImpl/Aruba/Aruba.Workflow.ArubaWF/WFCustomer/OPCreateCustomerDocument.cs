using System.Diagnostics.Eventing.Reader;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPCreateCustomerDocument : OperationBase<DTO.CreateCustomerDocumentRequestInternal, int, NullWorkflowOperationValidator<DTO.CreateCustomerDocumentRequestInternal>>
    {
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
            DELIVERY_ModelInterface deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);            
            try
            {
                deliveryModelInterface.BeginTransaction();
                var customerDocumentId = deliveryModelInterface.CreateCustomerDocument(Parameter);
                
                deliveryModelInterface.CreateCustomerDocumentLogEvent(
                   customerDocumentId,
                   DTO.Enums.CustomerDocumentLogEventTypes.InsertDocument,
                   Parameter.Login,
                   $"Upload document"
                   );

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