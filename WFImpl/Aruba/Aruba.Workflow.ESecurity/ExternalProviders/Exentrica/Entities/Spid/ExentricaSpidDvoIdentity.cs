using System;

namespace Aruba.Workflow.ESecurity.ExternalProviders.Exentrica.Entities
{
    public class ExentricaSpidDvoIdentity
    {
        public int IdDevisu { get; set; }
        public int Retry { get; set; }
        public string Attributo { get; set; }
        public DateTime tsDevisu { get; set; }
        public ExentricaSpidDvoIdentityType TypeDevisu { get; set; }
        public ExentricaSpidDvoIdentityTypeResult TypeResultDevisu { get; set; }

    }
}