using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class VpsServerBaseInfo : ServerBaseInfo
    {
        public string ServiceName { get; set; }
        public bool Renewable { get; set; }

    }
}
