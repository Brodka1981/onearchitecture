using System.Collections.Generic;

namespace Aruba.Business.DTO.ReverseDNS
{
	public class RDnsUpdateModel
	{
		public int IPAddressID { get; set; }

		public List<string> Hosts { get; set; }
	}
}