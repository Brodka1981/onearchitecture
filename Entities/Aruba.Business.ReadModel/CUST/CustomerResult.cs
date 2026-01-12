using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
	public class CustomerResult
	{
		//public int BrandID { get; set; }
		public string BrandName { get; set; }
		//public int CompanyID { get; set; }
		public string CompanyName { get; set; }
		public string BrandCode { get; set; }
		public string CompanyCode { get; set; }



		//public int CustomerID { get; set; }
		public string CustomerCode { get; set; }
		public SubjectLegalType SubjectLegalTypeID { get; set; }
		public string CustomerFirstName { get; set; }
		public string CustomerLastName { get; set; }
		public string CustomerBusinessName { get; set; }
		public string UserName { get; set; }
		public string CloudUserName { get; set; }
		public string FiscalCode { get; set; }
		public string VatNumber1 { get; set; }
		public string VatNumber2 { get; set; }
		public PhoneNumber PhoneNumber { get; set; }
		public PhoneNumber MobilePhoneNumber { get; set; }
		public PhoneNumber FaxNumber { get; set; }
		public string Email { get; set; }
		public string SecondaryEmail { get; set; }

        public bool HasHosting { get; set; }
		public bool HasSignature { get; set; }
		public bool HasTimeStamp { get; set; }
		public bool HasHousing { get; set; }
		public bool HasPrivateCloud { get; set; }

		public bool HasDefaultPriceList { get; set; }
		public string PriceListCode { get; set; }
		public string PriceListName { get; set; }

		public string StateCode { get; set; }
		public string ProvinceCode { get; set; }
		public string Commune { get; set; }
		public string Address { get; set; }
		public bool IsCloudRetailer { get; set; }
        public string ZipCode { get; set; }
	}
}
