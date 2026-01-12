using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.CustArea.Controllers.Invoices
{
    public class CustomerInvoicesController : ApiControllerBase
    {
        public ApiResponse<ReadModel.InvoicesResult> GetInvoices(string fiscalCode, string vatNumber, string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var response = new ApiResponse<ReadModel.InvoicesResult>();

            try
            {
                TECHNO_CUST_ReadModelInterface readModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = readModelInterface.GetInvoices(UserContext.IDAnagraficaTechnorail.Value, fiscalCode, vatNumber, sortBy, sortMode, currentPage, pageSize);
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.InvoicesResult>(MessageCodesCustomerInvoices.ERR_INVOICES_GET_INVOICES_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        public ApiResponse<List<ReadModel.FiscalData>> GetFiscalCodesAndVatNumbers()
        {
            var response = new ApiResponse<List<ReadModel.FiscalData>>();

            try
            {
                TECHNO_CUST_ReadModelInterface readModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = readModelInterface.GetFicalCodesAndVatNumbers(UserContext.IDAnagraficaTechnorail.Value);
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ReadModel.FiscalData>>(MessageCodesCustomerInvoices.ERR_INVOICES_GET_FISCAL_CODES_AND_VAT_NUMBERS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        public ApiResponse<string> GetInvoiceAsPDF(int documentId, string fiscalCode, string vatNumber)
        {
            var response = new ApiResponse<string>();

            try
            {
                TECHNO_CUST_ReadModelInterface readModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = readModelInterface.GetInvoiceAsPDF(documentId, UserContext.IDAnagraficaTechnorail.Value, fiscalCode, vatNumber);
                response.Success = true;
                return response;
            }
            catch (UnauthorizedAccessException ex)
            {
                return new ApiResponse<string>(MessageCodesCustomerInvoices.ERR_INVOICES_GET_UNAUTHORIZED_ACCESS_TO_INVOICE_AS_PDF_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<string>(MessageCodesCustomerInvoices.ERR_INVOICES_GET_INVOICE_AS_PDF_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }
    }
}