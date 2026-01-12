using System;

namespace Aruba.Provisioning.Gateway.DNSLookup.DNS
{
	public class RecordTSIG : Record
	{
		public string ALGORITHMNAME;
		public long TIMESIGNED;
		public UInt16 FUDGE;
		public UInt16 MACSIZE;
		public byte[] MAC;
		public UInt16 ORIGINALID;
		public UInt16 ERROR;
		public UInt16 OTHERLEN;
		public byte[] OTHERDATA;

		public RecordTSIG(RecordReader rr)
		{
			ALGORITHMNAME = rr.ReadDomainName();
			TIMESIGNED = rr.ReadUInt32() << 32 | rr.ReadUInt32();
			FUDGE = rr.ReadUInt16();
			MACSIZE = rr.ReadUInt16();
			MAC = rr.ReadBytes(MACSIZE);
			ORIGINALID = rr.ReadUInt16();
			ERROR = rr.ReadUInt16();
			OTHERLEN = rr.ReadUInt16();
			OTHERDATA = rr.ReadBytes(OTHERLEN);
		}

		public override string ToString()
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
			dateTime = dateTime.AddSeconds(TIMESIGNED);
			string printDate = dateTime.ToShortDateString() + " " + dateTime.ToShortTimeString();
			return string.Format("{0} {1} {2} {3} {4}",
				ALGORITHMNAME,
				printDate,
				FUDGE,
				ORIGINALID,
				ERROR);
		}
	}
}
