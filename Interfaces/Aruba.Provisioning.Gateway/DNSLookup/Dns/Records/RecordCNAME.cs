using System;

namespace Aruba.Provisioning.Gateway.DNSLookup.DNS
{
	public class RecordCNAME : Record
	{
		public string CNAME;

		public RecordCNAME(RecordReader rr)
		{
			CNAME = rr.ReadDomainName();
		}

		public override string ToString()
		{
			return CNAME;
		}
	}
}
