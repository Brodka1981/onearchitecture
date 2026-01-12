using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Office365.MicrosoftGraph.Models
{
    public abstract class DomainDnsRecord
    {
        public string Id { get; set; }
        public bool IsOptional { get; set; }
        public string Label { get; set; }
        public string RecordType { get; set; }
        public string SupportedService { get; set; }
        public int Ttl { get; set; }
    }

    public class DomainDnsTxtRecord : DomainDnsRecord
    {
        public string Text { get; set; }
    }

    public class DomainDnsMxRecord : DomainDnsRecord
    {
        public string MailExchange { get; set; }
        public int Preference { get; set; }
    }
}
