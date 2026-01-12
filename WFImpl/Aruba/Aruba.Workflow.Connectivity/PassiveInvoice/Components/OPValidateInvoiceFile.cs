using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPValidateInvoiceFile : OperationBase<DTO.PassiveInvoiceValidateInvoiceFileRequest, ReadModel.PassiveInvoiceValidateInvoiceFileResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceValidateInvoiceFileRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPValidateInvoiceFile(DTO.PassiveInvoiceValidateInvoiceFileRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceValidateInvoiceFileResponse();
            Result.ErrorDescription = string.Empty;

            try
            {
                var etl = EtlFactory.GetEtlFromInvoiceType(Parameter.TemplateTypeId, deliveryReadModelInterface);

                var validateModel = new ValidateModel
                {
                    FileContent = Parameter.FileContent
                };

                var validateResult = etl.Validate(validateModel);
                if (validateResult.Errors.Any())
                {
                    Result.ErrorDescription = string.Join(Environment.NewLine, validateResult.Errors.Select(e => $"Record n° {e.LineNumber}: {e.Description}"));
                }

                Result.TotalLines = validateResult.TotalLines;
                Result.IsValid = validateResult.IsFileValid;
            }
            catch (WorkflowOperationException e)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_VALIDATEINVOICEFILE, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
