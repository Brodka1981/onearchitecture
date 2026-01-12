
namespace Aruba.Provisioning.Gateway.DNSLookup.DNS
{
	public class RecordA : Record
	{
		public System.Net.IPAddress Address;

		public RecordA(RecordReader rr)
		{
			Address = new System.Net.IPAddress(rr.ReadBytes(4));
		}

		public override string ToString()
		{
			return Address.ToString();
		}
	}
}
