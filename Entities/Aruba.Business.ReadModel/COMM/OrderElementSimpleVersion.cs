using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class OrderElementSimpleVersion
    {
        public int ElementNumber { get; set; }
        public int? ParentElementNumber { get; set; }
    }
}
