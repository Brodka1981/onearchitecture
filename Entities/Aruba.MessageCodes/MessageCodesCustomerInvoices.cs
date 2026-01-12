using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesCustomerInvoices
    {
        public static MessageCode ERR_INVOICES_GET_INVOICES_FAILED = new MessageCode("ERR_INVOICES_GET_INVOICES_FAILED", "Error encountered while getting invoices.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_INVOICES_GET_INVOICE_AS_PDF_FAILED = new MessageCode("ERR_INVOICES_GET_INVOICE_AS_PDF_FAILED", "Error encountered while getting invoice as PDF file.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_INVOICES_GET_FISCAL_CODES_AND_VAT_NUMBERS_FAILED = new MessageCode("ERR_INVOICES_GET_FISCAL_CODES_AND_VAT_NUMBERS_FAILED", "Error encountered while getting fiscal codes and vat numbers.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_INVOICES_GET_UNAUTHORIZED_ACCESS_TO_INVOICE_AS_PDF_FAILED = new MessageCode("ERR_INVOICES_GET_UNAUTHORIZED_ACCESS_TO_INVOICE_AS_PDF_FAILED", "Error encountered while getting to invoice which you aren't owner", MessageCode.enMessageType.Error);
    }
}
