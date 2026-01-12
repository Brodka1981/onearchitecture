using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommContractsSAPMaterialMappings
    {
        //public string tabId { get; set; }
        public long mapping_id { get; set; }
        public string package_id { get; set; }
        public string order_article_id { get; set; }
        public string item_article_id { get; set; }
        public string osa_id { get; set; }
        public string item_id { get; set; }
        public string legacy_item_version { get; set; }
        public string sap_material_no { get; set; }
        public string sap_characteristics { get; set; }

    }
}
