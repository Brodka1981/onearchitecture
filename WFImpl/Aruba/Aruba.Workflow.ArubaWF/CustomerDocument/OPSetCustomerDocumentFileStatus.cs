using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    public class OPSetCustomerDocumentFileStatus : OperationBase<DTO.SetCustomerDocumentFileStatus, bool, NullWorkflowOperationValidator<DTO.SetCustomerDocumentFileStatus>>
    {
        public OPSetCustomerDocumentFileStatus(DTO.SetCustomerDocumentFileStatus parameter) : base(parameter)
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
            DELIVERY_ModelInterface modelInterface = new DELIVERY_ModelInterface(UserContext);
            DELIVERY_ReadModelInterface readModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            try
            {
                DateTime processingDateTime = DateTime.UtcNow;
                modelInterface.BeginTransaction();

                modelInterface.UpdateCustomerDocumentFileStatus(Parameter.CustomerDocumentFileId, Parameter.CustomerDocumentId, Parameter.ValidationStatus, Parameter.OperatorName,processingDateTime, Parameter.RejectionReason);                

                modelInterface.CommitTransaction();
                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                modelInterface.RollbackTransaction();
                throw wex;
            }
            catch (Exception e)
            {
                modelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_UPDATE_FILE_STATUS_FAILED)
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
