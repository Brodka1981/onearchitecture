using System;

namespace Aruba.Provisioning.Gateway.DNSLookup.DNS
{
	public class RecordAFSDB : Record
	{
		public ushort SUBTYPE;
		public string HOSTNAME;

		public RecordAFSDB(RecordReader rr)
		{
			SUBTYPE = rr.ReadUInt16();
			HOSTNAME = rr.ReadDomainName();
		}

		public override string ToString()
		{
			return string.Format("{0} {1}", SUBTYPE, HOSTNAME);
		}
	}
}
