using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceEntryTypes
    {
        public int PassiveInvoiceEntryTypeId { get; set; }
        public string Name { get; set; }
        public PassiveInvoiceEntryTemporalType PassiveInvoiceEntryTemporalTypeId { get; set; }
    }
}
