using System;
using System.Text;

namespace Aruba.Provisioning.Gateway.DNSLookup.DNS
{
	public class RecordLOC : Record
	{
		public byte VERSION;
		public byte SIZE;
		public byte HORIZPRE;
		public byte VERTPRE;
		public UInt32 LATITUDE;
		public UInt32 LONGITUDE;
		public UInt32 ALTITUDE;

		private string SizeToString(byte s)
		{
			string strUnit = "cm";
			int intBase = s >> 4;
			int intPow = s & 0x0f;
			if (intPow >= 2)
			{
				intPow -= 2;
				strUnit = "m";
			}

			StringBuilder sb = new StringBuilder();
			sb.AppendFormat("{0}", intBase);
			for (; intPow > 0; intPow--)
				sb.Append('0');
			sb.Append(strUnit);
			return sb.ToString();
		}

		private string LonToTime(UInt32 r)
		{
			UInt32 Mid = 2147483648;
			char Dir = 'E';
			if (r > Mid)
			{
				Dir = 'W';
				r -= Mid;
			}
			double h = r / (360000.0 * 10.0);
			double m = 60.0 * (h - (int)h);
			double s = 60.0 * (m - (int)m);
			return string.Format("{0} {1} {2:0.000} {3}", (int)h, (int)m, s, Dir);
		}

		private string ToTime(UInt32 r, char Below,char Above)
		{
			UInt32 Mid = 2147483648; // 2^31
			char Dir = '?';
			if (r > Mid)
			{
				Dir = Above;
				r -= Mid;
			}
			else
			{
				Dir = Below;
				r = Mid - r;
			}
			double h = r / (360000.0 * 10.0);
			double m = 60.0 * (h - (int)h);
			double s = 60.0 * (m - (int)m);
			return string.Format("{0} {1} {2:0.000} {3}", (int)h, (int)m, s, Dir);
		}

		private string ToAlt(UInt32 a)
		{
			double alt = (a / 100.0) - 100000.00;
			return string.Format("{0:0.00}m", alt);
		}

		public RecordLOC(RecordReader rr)
		{
			VERSION = rr.ReadByte(); // must be 0!
			SIZE = rr.ReadByte();
			HORIZPRE = rr.ReadByte();
			VERTPRE = rr.ReadByte();
			LATITUDE = rr.ReadUInt32();
			LONGITUDE = rr.ReadUInt32();
			ALTITUDE = rr.ReadUInt32();
		}

		public override string ToString()
		{
			return string.Format("{0} {1} {2} {3} {4} {5}",
				ToTime(LATITUDE,'S','N'),
				ToTime(LONGITUDE,'W','E'),
				ToAlt(ALTITUDE),
				SizeToString(SIZE),
				SizeToString(HORIZPRE),
				SizeToString(VERTPRE));
		}

	}
}
