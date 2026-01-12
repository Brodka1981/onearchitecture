using System.Diagnostics.Eventing.Reader;
using Aruba.Business.DTO;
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
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPSetCustomerDocumentStatus : OperationBase<UpdateCustomerDocumentStatus, bool, NullWorkflowOperationValidator<UpdateCustomerDocumentStatus>>
    {
        public OPSetCustomerDocumentStatus(UpdateCustomerDocumentStatus parameter) : base(parameter)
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

            try
            {
                modelInterface.BeginTransaction();                

                if (Parameter.ValidationStatus == DTO.Enums.CustomerDocumentValidationStatus.Invalid)
                {
                    modelInterface.DeleteCustomerDocumentFiles(ConfigurationManager.AppSettings["CustomerDocumentPath"], Parameter.CustomerDocumentId);                    
                }

                modelInterface.UpdateCustomerDocumentStatus(Parameter.CustomerDocumentId, Parameter.ValidationStatus, Parameter.RejectionReason);
                modelInterface.CreateCustomerDocumentLogEvent(Parameter.CustomerDocumentId, DTO.Enums.CustomerDocumentLogEventTypes.ChangedValidationStatus,
                  Parameter.OperatorName, $"Change validation status: {Enum.GetName(typeof(DTO.Enums.CustomerDocumentValidationStatus), Parameter.ValidationStatus)}");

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