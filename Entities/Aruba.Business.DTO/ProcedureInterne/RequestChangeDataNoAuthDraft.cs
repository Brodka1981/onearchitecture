using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class RequestChangeDataNoAuthDraft
    {
        public Guid? RequestId { get; set; }
	    public RequestChangeDataNoAuthType RequestType { get; set; }	
	    public string FirstName { get; set; }
	    public string LastName { get; set; }
	    public string FiscalCode { get; set; }
	    public string Country { get; set; }
        public string CountryCode { get; set; }
        public string Province { get; set; }
        public string ProvinceCode { get; set; }
        public string City { get; set; }
        public string CityCode { get; set; }
        public string Address { get; set; }
	    public string ZipCode { get; set; }
	    public RequestChangeDataNoAuthPersonType UserType { get; set; }
        public string VatNumber { get; set; }
	    public string BusinessName { get; set; }
	    public string MobilePhone { get; set; }
	    public string PEC { get; set; }
	    public string UserName { get; set; }
        public string Email { get; set; }
	    public string IPClient { get; set; }
	    public string UserAgentClient { get; set; }	    
		public string OTPDisplaySerialNumber { get; set; }
    }
}
