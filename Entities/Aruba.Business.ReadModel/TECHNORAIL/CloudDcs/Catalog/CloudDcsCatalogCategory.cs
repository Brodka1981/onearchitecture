using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsCatalogCategory
    {
        public string Code { get; set; }
        public List<CloudDcsCatalogElement> Elements { get; set; }

        public CloudDcsCatalogCategory() 
        {
            Code = string.Empty;
            Elements = new List<CloudDcsCatalogElement>();
        }

        public CloudDcsCatalogCategory(string code)
        {
            Code = code;
            Elements = new List<CloudDcsCatalogElement>();
        }
    }
}
