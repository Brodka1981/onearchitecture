using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.WebApi.Controllers
{   

    public class UpdateCustomerDocumentValidator : ApiControllerValidatorBase<DTO.UpdateCustomerDocumentRequestInternal>
    {
        public UpdateCustomerDocumentValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.UpdateCustomerDocumentRequestInternal request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_INVALID_REQUEST);
            }

            if (request.ServiceId < 0)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED.AddPar(nameof(request.ServiceId)));
            }

            if (request.CustomerDocumentId < 0)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED.AddPar(nameof(request.CustomerDocumentId)));
            }

            if (request.IssueDate == null || string.IsNullOrEmpty(request.IssueDate.SecureData))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED.AddPar(nameof(request.IssueDate)));
            }

            if (request.IssueDate.SecureData.Length > 150)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_INVALID.AddPar(nameof(request.IssueDate)));
            }

            DateTime date;
            if (!DateTime.TryParse(request.IssueDate.GetClearTextValue(), out date)
                || date.Date < DateTime.UtcNow.AddYears(-60).Date || date.Date > DateTime.UtcNow.Date)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_RELEASED_DATE_INVALID);
            }

            if (request.IssuingBody == null || string.IsNullOrEmpty(request.IssuingBody.SecureData))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED.AddPar(nameof(request.IssuingBody)));
            }

            if (request.IssuingBody.SecureData.Length > 255)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_INVALID.AddPar(nameof(request.IssuingBody)));
            }

            if (request.Name == null || string.IsNullOrEmpty(request.Name.SecureData))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED.AddPar(nameof(request.Name)));
            }

            if (request.Name.SecureData.Length > 255)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_INVALID.AddPar(nameof(request.Name)));
            }

            if (request.Surname == null || string.IsNullOrEmpty(request.Surname.SecureData))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED.AddPar(nameof(request.Surname)));
            }

            if (request.Surname.SecureData.Length > 255)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_INVALID.AddPar(nameof(request.Surname)));
            }

            if (request.Number == null || string.IsNullOrEmpty(request.Number.SecureData))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED.AddPar(nameof(request.Number)));
            }

            if (request.Number.SecureData.Length > 150)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_INVALID.AddPar(nameof(request.Number)));
            }

            if (request.ExpiringDate == null)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_DATA_REQUIRED.AddPar(nameof(request.ExpiringDate)));
            }     
            
            if (request.ExpiringDate.Value.Date < DateTime.UtcNow.AddDays(10).Date || request.ExpiringDate.Value.Date > DateTime.UtcNow.AddYears(11).Date)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_EXPIRING_DATE_INVALID);                
            }
        }
    }
}