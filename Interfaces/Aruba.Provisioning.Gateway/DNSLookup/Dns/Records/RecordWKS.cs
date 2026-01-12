using System;

namespace Aruba.Provisioning.Gateway.DNSLookup.DNS
{
	public class RecordWKS : Record
	{
		public string ADDRESS;
		public int PROTOCOL;
		public byte[] BITMAP;

		public RecordWKS(RecordReader rr)
		{
			ushort length = rr.ReadUInt16(-2);
			ADDRESS = string.Format("{0}.{1}.{2}.{3}",
				rr.ReadByte(),
				rr.ReadByte(),
				rr.ReadByte(),
				rr.ReadByte());
			PROTOCOL = (int)rr.ReadByte();
			length -= 5;
			BITMAP = new byte[length];
			BITMAP = rr.ReadBytes(length);
		}

		public override string ToString()
		{
			return string.Format("{0} {1}",ADDRESS,PROTOCOL);
		}
	}
}
