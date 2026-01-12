using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class InvoiceResult
    {
        public int Id { get; set; }
        public int PersonalDataId { get; set; }
        public string DocNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal DocTotalAmount { get; set; }
        public string Currency { get; set; }
        public InvoicePersonalData PersonalData { get; set; }
        public InvoiceDocumentType DocumentType { get; set; }
        public InvoiceDocumentState DocumentState { get; set; }
        public List<InvoiceOrderUsername> DocumentOrderUsername { get; set; }
    }

        

    public class InvoicePersonalData
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int ChannelId { get; set; }
        public int ClientTypeId { get; set; }
        public string InvoicingId { get; set; }
        public string FiscalCode { get; set; }
        public string VatNumber { get; set; }
        public string FiscalData { get; set; }
        public string BusinessName { get; set; }        
    }   

    public class InvoiceDocumentState
    {
        public string Code { get; set; }
        public string Description { get; set; }        
    }

    public class InvoiceDocumentType
    {
        public string Code { get; set; }
        public string Description { get; set; }
    }

    public class InvoiceOrderUsername
    {
        public int AccountId { get; set; }
        public string LegacyOrderId { get; set; }
    }
}
