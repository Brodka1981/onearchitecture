using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class Geography
    {
        public int GeographyID { get; set; }
        public string GeographyCode { get; set; }
        public int GeographyTypeID { get; set; }
        public string PhonePrefix { get; set; }
        public string Name { get; set; }
        public Geography[] Children { get; set; }
    }
}
