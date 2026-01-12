using System.Collections.Generic;
using System.Text;

namespace Aruba.Provisioning.Gateway.DNSLookup.DNS
{
	public class RecordTXT : Record
	{
		public List<string> TXT;

		public RecordTXT(RecordReader rr, int Length)
		{
			int pos = rr.Position;
			TXT = new List<string>();
			while ((rr.Position - pos) < Length)
				TXT.Add(rr.ReadString());
		}

		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();
			foreach (string txt in TXT)
				sb.AppendFormat("\"{0}\" ", txt);
			return sb.ToString().TrimEnd();
		}
	}
}
