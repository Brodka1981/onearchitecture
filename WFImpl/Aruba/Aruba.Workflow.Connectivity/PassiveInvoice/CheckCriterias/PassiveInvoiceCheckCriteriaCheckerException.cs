using Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Models;
using System;
using System.Runtime.Serialization;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias
{
    public class PassiveInvoiceCheckCriteriaCheckerException : Exception
    {
        public InvoiceItemContext InvoiceItemContext { get; }

        public PassiveInvoiceCheckCriteriaCheckerException()
        {
        }

        public PassiveInvoiceCheckCriteriaCheckerException(string message, InvoiceItemContext invoiceItemContext) : base(message)
        {
            InvoiceItemContext = invoiceItemContext;
        }

        public PassiveInvoiceCheckCriteriaCheckerException(string message, InvoiceItemContext invoiceItemContext, Exception innerException) : base(message, innerException)
        {
            InvoiceItemContext = invoiceItemContext;
        }

        protected PassiveInvoiceCheckCriteriaCheckerException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
