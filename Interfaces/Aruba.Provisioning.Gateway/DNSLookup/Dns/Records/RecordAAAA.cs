using System;

namespace Aruba.Provisioning.Gateway.DNSLookup.DNS
{
	public class RecordAAAA : Record
	{
		public System.Net.IPAddress Address;

		public RecordAAAA(RecordReader rr)
		{
			System.Net.IPAddress.TryParse(
				string.Format("{0:x}:{1:x}:{2:x}:{3:x}:{4:x}:{5:x}:{6:x}:{7:x}",
				rr.ReadUInt16(),
				rr.ReadUInt16(),
				rr.ReadUInt16(),
				rr.ReadUInt16(),
				rr.ReadUInt16(),
				rr.ReadUInt16(),
				rr.ReadUInt16(),
				rr.ReadUInt16()), out this.Address);
		}

		public override string ToString()
		{
			return Address.ToString();
		}
	}
}
