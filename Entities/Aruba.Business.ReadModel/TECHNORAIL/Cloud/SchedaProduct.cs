using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SchedaProduct
    {
        public int SchedaProductId { get; set; }
        public string Description { get; set; }
        public string CodeC4C { get; set; }
        public string EnCodeC4C { get; set; }
        public bool IsEnable { get; set; }

    }
}
