using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class RequestChangeDataNoAuthNote
    {
        public int IdNote { get; set; }
        public string Text { get; set; }
        public DateTime DateIns { get; set; }
        public string Operator { get; set; }
    }
}
