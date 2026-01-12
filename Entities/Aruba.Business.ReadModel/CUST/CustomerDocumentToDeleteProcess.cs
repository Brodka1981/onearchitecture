using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDocumentToDeleteProcess
    {
        public int CustomerDocumentId { get; set; }                
        public int? ServiceId { get; set; }
        public int? OrderId { get; set; }
    }
}
