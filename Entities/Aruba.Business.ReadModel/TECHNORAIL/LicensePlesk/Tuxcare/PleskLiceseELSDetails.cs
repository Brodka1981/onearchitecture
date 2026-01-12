using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PleskLiceseELSDetails
    {
        public string ownerId { get; set; }
        public KeyIdentifiers keyIdentifiers { get; set; }
        public string nickname { get; set; }
        public int productConfigurationId { get; set; }
        public List<PleskItems> items { get; set; }
        public DateTime creationDate { get; set; }
        public DateTime lastModificationDate { get; set; }
        public DateTime updateDate { get; set; }
        public DateTime expirationDate { get; set; }
        public DateTime susExpirationDate { get; set; }
        public string susStatus { get; set; }
        public string status { get; set; }
        public bool terminated { get; set; }
        public bool suspended { get; set; }
        public bool ownerSuspended { get; set; }
        public bool autoRenew { get; set; }
        public bool restrictIPBinding { get; set; }
        public List<object> frauds { get; set; }
        public DateTime lastReportingDate { get; set; }
        public string lastReportingIp { get; set; }
        public string lastReportingOs { get; set; }
        public List<ChildKeyIdentifier> childKeyIdentifiers { get; set; }
        public bool isEls { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class ChildKeyIdentifier
    {
        public int keyId { get; set; }
        public string keyNumber { get; set; }
        public string activationCode { get; set; }
    }

    public class PleskItems
    {
        public string item { get; set; }
    }

    public class KeyIdentifiers
    {
        public int keyId { get; set; }
        public string keyNumber { get; set; }
        public string activationCode { get; set; }
    }

   
    
    


}
