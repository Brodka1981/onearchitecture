using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Askme.Models
{
    public class AskmeComment
    {
        public string Type { get; set; }
        public DateTime Date { get; set; }
        public AskmeUser CreatedBy { get; set; }
        public string Note { get; set; }
    }
}
