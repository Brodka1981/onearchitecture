using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Askme.Models
{
    public class AskmeRequestAttribute
    {
        public int SecionId { get; set; }
        public int? ProductNameAttrId { get; set; }
        public int? ProductTypeAttrId { get; set; }
    }
}
