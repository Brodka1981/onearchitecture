using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ServiceExpiryConfigurationRecipient
    {
        public RecipientType RecipientCode { get; set; }
        public int Index { get; set; }
    }

    public enum RecipientType
    {
        AccountCell = 1,
        AccountPhone,
        OwnerCell,
        OwnerPhone,
        InvoicingCell,
        InvoicingPhone,
        AccountEmail,
        OwnerEmail,
        InvoicingEmail
    }
}
