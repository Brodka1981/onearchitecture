using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aruba.Business.Billing.DTO;

namespace Aruba.Interfaces.ImportPaymentProvider
{
    public interface IImportPaymentProvider
    {
        DecodedPaymentFile ReadFile(int PaymentFileID, byte[] content);
    }
}
