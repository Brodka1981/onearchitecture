using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ServiceNote
    {
        public int ServiceId { get; set; }
        public string ServiceTableName { get; set; }
        public string Text { get; set; }
        public string Operator { get; set; }
        public int? Priority { get; set; }        
    }
}
