using Aruba.Config;
using Aruba.Config.Entities;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Utils;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.WebApi.Controllers.Invoice
{
    public class SetCustomerAreaInvoiceDataValidator : ApiControllerValidatorBase<DTO.SetCustomerAreaInvoiceData>
    {
        private readonly INVOICE_ReadModelInterface _invoiceReadModel;

        public SetCustomerAreaInvoiceDataValidator(ApiControllerBase controller) : base(controller)
        {
            _invoiceReadModel = new INVOICE_ReadModelInterface(controller.UserContext);
        }

        public override void Validate(DTO.SetCustomerAreaInvoiceData body)
        {
            List<ValidationResult> validationResults = new List<ValidationResult>();

            if (body == null)
                throw new WorkflowOperationException(MessageCodesInvoice.VLD_SETINVOICEDATA_INVOICE_REQUIRED);

            if (IsFiscalCodeRequired(body.CustomerType, body.CountryCode, body.FiscalCode))
            {
                if (body.CustomerType == DTO.Enums.InvoiceCustomerType.Company_Business || body.CustomerType == DTO.Enums.InvoiceCustomerType.PublicAdministration)
                {
                    if (!FiscalValidator.IsVatValid(body.FiscalCode, body.CountryCode))
                        validationResults.Add(new ValidationResult(body.GetType().UnderlyingSystemType.FullName, "FiscalCode", -1, 2));
                }
                else
                {
                    if (!FiscalValidator.IsFiscalCodeValid(body.FiscalCode, body.Firstname, body.Surname, body.CountryCode))
                        validationResults.Add(new ValidationResult(body.GetType().UnderlyingSystemType.FullName, "FiscalCode", -1, 2));                    
                }
            }

            if (IsVatRequired(body.CustomerType, body.CountryCode, body.VatCode))
            {
                if (!FiscalValidator.IsVatValid(body.VatCode, body.CountryCode))
                    validationResults.Add(new ValidationResult(body.GetType().UnderlyingSystemType.FullName, "VatCode", -1, 2));

            }

            if (validationResults.Count > 0)
                throw new ValidationException(new ValidationResultSummary(validationResults));

            var response = _invoiceReadModel.GetRejectedInvoiceData(body.InvoiceId);
            if (response == null)
                throw new WorkflowOperationException(MessageCodesInvoice.VLD_SETINVOICEDATA_INVOICE_NOTEXISTS);

            var rejectedInvoiceIDs = _invoiceReadModel.GetRejectedInvoiceIDs();
            if (!rejectedInvoiceIDs.Contains(body.InvoiceId))
                throw new WorkflowOperationException(MessageCodesInvoice.VLD_SETINVOICEDATA_INVOICE_NOTEXISTS);
                                 

            var orderId = response.Orders.FirstOrDefault();
            if (response.InvoiceData == null || string.IsNullOrEmpty(response.InvoiceData.Login) || response.InvoiceData.Login != Controller.UserContext.UserName)
                throw new WorkflowOperationException(MessageCodesInvoice.VLD_SETINVOICEDATA_INVALID_OWNER);
        }

        private bool IsVatRequired(DTO.Enums.InvoiceCustomerType customerType, string countryCode, string vatNumber)
        {
            List<DTO.Enums.InvoiceCustomerType> itCustomerTypes = new List<DTO.Enums.InvoiceCustomerType>() {
                DTO.Enums.InvoiceCustomerType.Freelance,
                DTO.Enums.InvoiceCustomerType.Company_Business,
                DTO.Enums.InvoiceCustomerType.IndividualBusiness,
                DTO.Enums.InvoiceCustomerType.PublicAdministration
            };
            List<DTO.Enums.InvoiceCustomerType> notItCustomerTypes = new List<DTO.Enums.InvoiceCustomerType>() {
                DTO.Enums.InvoiceCustomerType.Freelance,
                DTO.Enums.InvoiceCustomerType.Company_Business,
                DTO.Enums.InvoiceCustomerType.IndividualBusiness
            };

            if (countryCode.ToUpper() == "IT" && itCustomerTypes.Contains(customerType))
                return true;

            if (countryCode.ToUpper() != "IT" && notItCustomerTypes.Contains(customerType) && !string.IsNullOrEmpty(vatNumber))
                return true;

            return false;
        }

        private bool IsFiscalCodeRequired(DTO.Enums.InvoiceCustomerType customerType, string countryCode, string fiscalCode)
        {
            List<DTO.Enums.InvoiceCustomerType> itCustomerTypes = new List<DTO.Enums.InvoiceCustomerType>() {
                DTO.Enums.InvoiceCustomerType.Individual,
                DTO.Enums.InvoiceCustomerType.Freelance,
                DTO.Enums.InvoiceCustomerType.Company_Business,
                DTO.Enums.InvoiceCustomerType.IndividualBusiness,
                DTO.Enums.InvoiceCustomerType.PublicAdministration
            };
            List<DTO.Enums.InvoiceCustomerType> notItCustomerTypes = new List<DTO.Enums.InvoiceCustomerType>() {
                DTO.Enums.InvoiceCustomerType.Individual
            };

            if (countryCode.ToUpper() == "IT" && itCustomerTypes.Contains(customerType))
                return true;

            if (countryCode.ToUpper() != "IT" && notItCustomerTypes.Contains(customerType) && !string.IsNullOrEmpty(fiscalCode))
                return true;

            return false;
        }
    }
}