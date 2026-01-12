using System;

namespace Aruba.Business.ReadModel
{
    public class AbuseIPAddressModel
    {
        public int IDIp { get; set; }
        public string IPAddress { get; set; }
        public string VMUniqueName { get; set; }
        public int DataCenter { get; set; }
        public DateTime? DataDisconnessione { get; set; }
        public DateTime DataCreazione { get; set; }
        public DateTime? DataModifica { get; set; }
        public DateTime? DataCancellazione { get; set; }
        public int IDSegnalazione { get; set; }
    }
}
