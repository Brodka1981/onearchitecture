using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper.CDN_Models
{
    class CDN_Hosting
    {
        public string name { get; set; }
        public string ip { get; set; }
        public bool cache_static { get; set; }
        public string ttl_cache_static { get; set; }
        public bool cache_dynamic { get; set; }
        public string ttl_cache_dynamic { get; set; }
        public bool bypass_cache { get; set; }
        public bool under_attack_mode { get; set; }
        public bool ssl_enabled { get; set; }
        public List<string> aliases { get; set; }
        public int id { get; set; }
        public DateTime created_date { get; set; }
        public DateTime updated_date { get; set; }
        public string zone { get; set; }
    }
}