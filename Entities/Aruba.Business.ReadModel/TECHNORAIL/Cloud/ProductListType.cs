using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ProductListType
    {
        public int ListTypeId { get; set; }
        public string CodeSAP { get; set; }
        public string ListName { get; set; }
        public string CodeC4C { get; set; }
        public string EnCodeC4C { get; set; }
    }
}
