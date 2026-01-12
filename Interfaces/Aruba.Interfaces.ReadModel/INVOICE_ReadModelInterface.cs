using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.INVOICE;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Aruba.Interfaces.ReadModel
{
    public class INVOICE_ReadModelInterface : ModelInterfaceBase
    {
        private readonly ArubaTechnorailDAL technorail = new ArubaTechnorailDAL();
        private readonly ArubaCommSysReadDAL dalCommSys = new ArubaCommSysReadDAL();

        public INVOICE_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public Aruba.Business.ReadModel.InvoiceData GetInvoicingData(string login, int companyId, Aruba.Business.ReadModel.enums.InvoiceServiceType serviceType, int? serviceId = null, string correlationID = null)
        {
            Aruba.Business.ReadModel.InvoiceData result = null;

            if (serviceId.HasValue)
            {
                //Try to call with serviceId
                result = GetInvoicingDataByServiceId(login, companyId, serviceType, serviceId.Value, correlationID);
                if (result == null)
                {
                    result = GetMainInvoicingData(login, companyId, serviceType, correlationID);
                }
            }
            else
            {
                result = GetMainInvoicingData(login, companyId, serviceType, correlationID);
            }

            return result;
        }

        public Aruba.Business.ReadModel.InvoiceData GetInvoicingDataByServiceId(string login, int companyId, Aruba.Business.ReadModel.enums.InvoiceServiceType serviceType, int serviceId, string correlationID = null)
        {
            using (HttpClient client = new HttpClient())
            {
                var eInvoicingSystemUri = ConfigurationManager.AppSettings["ArubaInvoicingSystemUri"];
                client.BaseAddress = new Uri(eInvoicingSystemUri);

                // Add an Accept header for JSON format.
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (!string.IsNullOrWhiteSpace(correlationID))
                {
                    client.DefaultRequestHeaders.Add("X-CorrelationID", correlationID);
                }

                var apiRequestUri = string.Empty;
                apiRequestUri = string.Format("api/Invoice/GetInvoicingData?IdService={0}&ServiceType={1}&IdCompany={2}", serviceId, serviceType, companyId);

                using (HttpResponseMessage response = client.GetAsync(apiRequestUri).Result)
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            return null;
                        }
                        else
                        {
                            var error = response.Content.ReadAsStringAsync().Result;
                            throw new WorkflowOperationException(MessageCodesInvoice.ERR_GETINVOICEINGDATA.AddPar((int)response.StatusCode, error, string.Format("{0}{1}", eInvoicingSystemUri, apiRequestUri)));
                        }
                    }

                    var json = response.Content.ReadAsStringAsync().Result;
                    var result = JsonSerializer.StringToObject<Aruba.Business.ReadModel.InvoiceData>(json);

                    return result;
                }
            }
        }

        public Aruba.Business.ReadModel.InvoiceData GetInvoicingDataByOrderId(int orderId, string correlationID = null)
        {
            using (HttpClient client = new HttpClient())
            {
                var eInvoicingSystemUri = ConfigurationManager.AppSettings["ArubaInvoicingSystemUri"];
                client.BaseAddress = new Uri(eInvoicingSystemUri);

                // Add an Accept header for JSON format.
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (!string.IsNullOrWhiteSpace(correlationID))
                {
                    client.DefaultRequestHeaders.Add("X-CorrelationID", correlationID);
                }

                var apiRequestUri = string.Empty;
                apiRequestUri = string.Format("api/Invoice/GetInvoiceDataByOrderId?idOrder={0}", orderId);

                using (HttpResponseMessage response = client.GetAsync(apiRequestUri).Result)
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            return null;
                        }
                        else
                        {
                            var error = response.Content.ReadAsStringAsync().Result;
                            throw new WorkflowOperationException(MessageCodesInvoice.ERR_GETINVOICEINGDATA.AddPar((int)response.StatusCode, error, string.Format("{0}{1}", eInvoicingSystemUri, apiRequestUri)));
                        }
                    }

                    var json = response.Content.ReadAsStringAsync().Result;
                    var result = JsonSerializer.StringToObject<Aruba.Business.ReadModel.InvoiceData>(json);

                    return result;
                }
            }
        }

        public Aruba.Business.ReadModel.InvoiceData GetMainInvoicingData(string login, int companyId, Aruba.Business.ReadModel.enums.InvoiceServiceType serviceType, string correlationID = null, bool eInvoicePriority = false)
        {
            using (HttpClient client = new HttpClient())
            {
                var eInvoicingSystemUri = ConfigurationManager.AppSettings["ArubaInvoicingSystemUri"];
                client.BaseAddress = new Uri(eInvoicingSystemUri);

                // Add an Accept header for JSON format.
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (!string.IsNullOrWhiteSpace(correlationID))
                {
                    client.DefaultRequestHeaders.Add("X-CorrelationID", correlationID);
                }

                string loginType = "1"; //1 -> Aruba
                var apiRequestUri = string.Empty;
                apiRequestUri = string.Format("api/Invoice/GetMainInvoicingData?Login={0}&LoginType={1}&ServiceType={2}&EInvoicingPriority={3}&IdCompany={4}", login, loginType, serviceType, eInvoicePriority, companyId);

                using (HttpResponseMessage response = client.GetAsync(apiRequestUri).Result)
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        var error = response.Content.ReadAsStringAsync().Result;
                        throw new WorkflowOperationException(MessageCodesInvoice.ERR_GETINVOICEINGDATA.AddPar((int)response.StatusCode, error, string.Format("{0}{1}", eInvoicingSystemUri, apiRequestUri)));
                    }

                    var json = response.Content.ReadAsStringAsync().Result;
                    var result = JsonSerializer.StringToObject<Aruba.Business.ReadModel.InvoiceData>(json);

                    return result;
                }
            }
        }

        public Aruba.Business.ReadModel.InvoiceData GetConsolidateInvoicingData(int orderId, int companyId, string correlationID = null, int? rifAnagrafica = null)
        {
            using (HttpClient client = new HttpClient())
            {
                var eInvoicingSystemUri = ConfigurationManager.AppSettings["ArubaInvoicingSystemUri"];
                client.BaseAddress = new Uri(eInvoicingSystemUri);

                // Add an Accept header for JSON format.
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (!string.IsNullOrWhiteSpace(correlationID))
                {
                    client.DefaultRequestHeaders.Add("X-CorrelationID", correlationID);
                }

                var apiRequestUri = string.Empty;
                apiRequestUri = string.Format("api/InvoiceOrder/GetConsolidateInvoicingData?IdOrder={0}&IdCompany={1}", orderId, companyId);

                if (rifAnagrafica.HasValue)
                {
                    apiRequestUri += string.Format("&RifAnagrafica={0}", rifAnagrafica);
                }

                using (HttpResponseMessage response = client.GetAsync(apiRequestUri).Result)
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        var error = response.Content.ReadAsStringAsync().Result;
                        throw new WorkflowOperationException(MessageCodesInvoice.ERR_GETINVOICEINGDATA.AddPar((int)response.StatusCode, error, string.Format("{0}{1}", eInvoicingSystemUri, apiRequestUri)));
                    }

                    var json = response.Content.ReadAsStringAsync().Result;
                    var result = JsonSerializer.StringToObject<Aruba.Business.ReadModel.InvoiceData>(json);

                    return result;
                }                
            }
        }

        public Aruba.Business.ReadModel.CustomerInvoiceIdentity GetCustomerInvoiceIdentity(string login, int companyId, Aruba.Business.ReadModel.enums.InvoiceServiceType serviceType, int? serviceId = null)
        {
            var invoicingData = GetInvoicingData(login, companyId, serviceType, serviceId);
            if (invoicingData != null)
            {
                return new Business.ReadModel.CustomerInvoiceIdentity()
                {
                    InvoicePec = invoicingData.InvoicePEC,
                    SdiCode = invoicingData.SDICode,
                    CustomerType = invoicingData.CustomerType,
                    Firstname=invoicingData.Firstname,
                    Surname=invoicingData.Surname,
                    BusinessName = invoicingData.BusinessName
                };
            }
            return null;
        }

        public int[] GetRejectedInvoiceIDs()
        {
            using (HttpClient client = new HttpClient())
            {
                var eInvoicingSystemUri = ConfigurationManager.AppSettings["ArubaInvoicingSystemUri"];
                client.BaseAddress = new Uri(eInvoicingSystemUri);

                // Add an Accept header for JSON format.
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                string login = UserContext.UserName;
                string loginType = "1"; //the same as in setInvoiceData
                string idCompany = UserContext.CompanyID.ToString();

                var apiRequestUri = string.Format("api/Invoice/GetRejectedInvoiceDataIDsByLogin?login={0}&loginType={1}&idCompany={2}", login, loginType, idCompany);

                using (HttpResponseMessage response = client.GetAsync(apiRequestUri).Result)
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new WorkflowOperationException(MessageCodesInvoice.ERR_GETREJECTEDINVOICEIDS_WEBSERVICE_ERROR.AddPar(response.ReasonPhrase));
                    }

                    var json = response.Content.ReadAsStringAsync().Result;
                    var result = JsonSerializer.StringToObject<int[]>(json);

                    return result;
                }
            }
        }

        public Business.ReadModel.INVOICE.GetRejectedInvoiceDataResponse GetRejectedInvoiceData(int idInvoiceData)
        {
            using (HttpClient client = new HttpClient())
            {
                var eInvoicingSystemUri = ConfigurationManager.AppSettings["ArubaInvoicingSystemUri"];
                client.BaseAddress = new Uri(eInvoicingSystemUri);

                // Add an Accept header for JSON format.
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var apiRequestUri = string.Format("api/Invoice/GetRejectedInvoiceData?idInvoiceData={0}", idInvoiceData.ToString());

                using (HttpResponseMessage response = client.GetAsync(apiRequestUri).Result)
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new WorkflowOperationException(MessageCodesInvoice.ERR_GETREJECTEDINVOICEDATA_WEBSERVICE_ERROR.AddPar(response.ReasonPhrase));
                    }

                    var json = response.Content.ReadAsStringAsync().Result;
                    var result = JsonSerializer.StringToObject<Business.ReadModel.INVOICE.GetRejectedInvoiceDataResponse>(json);

                    return result;
                }
            }
        }

        public List<InvoiceOrder> GetInvoiceOrderData(int[] orders)
        {
            List<InvoiceOrder> invoiceOrders = GetOrderNames(orders);

            foreach (var order in invoiceOrders)
            {
                var invoiceDate = GetConsolidateInvoicingData(order.OrderId, UserContext.CompanyID);
                order.RejectedReason = invoiceDate.SDIRejectedReason;                
            }

            return invoiceOrders;
        }

        public List<InvoiceOrder> GetOrderNames(int[] orderIds)
        {
            if (orderIds == null || orderIds.Length < 1)
                return null;

            return technorail.ArubaTechnorailContext.USP_GetOrdersNameForRejectedInvoices(string.Join(",", orderIds))
                .Select(s => new InvoiceOrder
                {
                    OrderId = s.IDOrdine,
                    Name = s.Name
                }).ToList();
        }

        public void FillAddressCodesForUser(Business.ReadModel.InvoiceData invoiceData)
        {
            if (CompatibilityLevel == enCompatibilityLevel.OldArch)
            {
                List<string> phonePrefixes = GetPhonePrefixes();
                string province = null;
                string provinceCode = null;
                string city = null;
                string cityCode = null;
                var countryCode = invoiceData.State != null
                    ? invoiceData.State.ToUpperInvariant()
                    : String.Empty;
                var isItalian = countryCode == "IT" || countryCode == "ITALY" || countryCode == "ITALIA";

                if (isItalian && !String.IsNullOrEmpty(invoiceData.State) && IsAnyCountry(invoiceData.State))
                {
                    province = invoiceData.Province;

                    if (!String.IsNullOrEmpty(province))
                    {
                        provinceCode = province.ToUpperInvariant();

                        if (IsProvinceMappedWithCountry(province, invoiceData.State))
                        {
                            city = invoiceData.City;

                            if (!String.IsNullOrEmpty(city))
                            {
                                var foundCity = GetCityByName(city);
                                if (foundCity != null)
                                {
                                    cityCode = foundCity.Code;
                                }
                            }
                        }
                    }
                }
                else if (!isItalian)
                {
                    provinceCode = invoiceData.State;
                    city = invoiceData.City;
                }

                invoiceData.CityCode = cityCode;
                invoiceData.StateProvinceCode = provinceCode;
                invoiceData.CountryCode = countryCode;
                invoiceData.PhoneNumber = ParsePhoneNumber(invoiceData.Phone, phonePrefixes);
                invoiceData.MobileNumber = ParsePhoneNumber(invoiceData.Cell, phonePrefixes);
                invoiceData.FaxNumber = ParsePhoneNumber(invoiceData.Fax, phonePrefixes);
            }
        }

        public GetRejectedInvoiceData MapRejectedInvoiceData(Business.ReadModel.INVOICE.GetRejectedInvoiceDataResponse rejectedInvoiceData, List<InvoiceOrder> invoiceOrders)
        {
            var result = new GetRejectedInvoiceData();

            result.Orders = invoiceOrders;
            result.InvoiceData = new RejectedInvoiceData()
            {
                IDInvoiceData = rejectedInvoiceData.InvoiceData.IDInvoiceData,
                BusinessName = rejectedInvoiceData.InvoiceData.BusinessName,
                City = rejectedInvoiceData.InvoiceData.City,
                CityCode = rejectedInvoiceData.InvoiceData.CityCode,
                Country = rejectedInvoiceData.InvoiceData.State,
                CountryCode = rejectedInvoiceData.InvoiceData.CountryCode,
                CustomerType = rejectedInvoiceData.InvoiceData.CustomerType,
                Email = rejectedInvoiceData.InvoiceData.Email,
                Firstname = rejectedInvoiceData.InvoiceData.Firstname,
                FiscalCode = rejectedInvoiceData.InvoiceData.FiscalCode,
                HouseNumber = rejectedInvoiceData.InvoiceData.HouseNumber,
                IDCompany = rejectedInvoiceData.InvoiceData.IDCompany,
                Login = rejectedInvoiceData.InvoiceData.Login,
                LoginType = rejectedInvoiceData.InvoiceData.LoginType,
                Phone = rejectedInvoiceData.InvoiceData.PhoneNumber,
                Mobile = rejectedInvoiceData.InvoiceData.MobileNumber,
                Fax = rejectedInvoiceData.InvoiceData.FaxNumber,
                PostalCode = rejectedInvoiceData.InvoiceData.PostalCode,
                Province = rejectedInvoiceData.InvoiceData.Province,
                ProvinceCode = rejectedInvoiceData.InvoiceData.StateProvinceCode,
                StreetAddress = rejectedInvoiceData.InvoiceData.Address,
                Surname = rejectedInvoiceData.InvoiceData.Surname,
                VatCode = rejectedInvoiceData.InvoiceData.VATCode
            };

            if (!string.IsNullOrEmpty(rejectedInvoiceData.InvoiceData.SDICode))
            {
                result.InvoiceData.InvoiceType = InvoiceType.SdiCode;
                result.InvoiceData.InvoiceTypeValue = rejectedInvoiceData.InvoiceData.SDICode;
            }
            else if (!string.IsNullOrEmpty(rejectedInvoiceData.InvoiceData.InvoicePEC))
            {
                result.InvoiceData.InvoiceType = InvoiceType.InvoicePec;
                result.InvoiceData.InvoiceTypeValue = rejectedInvoiceData.InvoiceData.InvoicePEC;
            }
            else
            {
                result.InvoiceData.InvoiceType = InvoiceType.Nothing;
            }

            result.Services = new List<Business.ReadModel.Invoice.Service>();
            foreach (var service in rejectedInvoiceData.Services)
            {
                result.Services.Add(new Business.ReadModel.Invoice.Service()
                {
                    AppName = service.AppName,
                    ClientIP = service.ClientIP,
                    CreatedOnUtc = service.CreatedOnUtc,
                    DeletedOnUtc = service.DeletedOnUtc,
                    IDInvoiceData = service.IDInvoiceData,
                    IDService = service.IDService,
                    IDServiceType = service.IDServiceType,
                    ServiceDescription = service.ServiceDescription,
                    UpdatedOnUtc = service.UpdatedOnUtc
                });
            }

            return result;
        }

        private bool IsAnyCountry(string countryCode)
        {
            if (String.IsNullOrEmpty(countryCode))
                return false;

            var outputParameter = new System.Data.Entity.Core.Objects.ObjectParameter("IsExists", typeof(bool));
            dalCommSys.Context.IsAnyCountry(countryCode, outputParameter);
            return (bool)outputParameter.Value;
        }

        private bool IsProvinceMappedWithCountry(string provinceCode, string countryCode)
        {
            if (String.IsNullOrEmpty(provinceCode) || String.IsNullOrEmpty(countryCode))
                return false;

            var outputParameter = new System.Data.Entity.Core.Objects.ObjectParameter("IsExists", typeof(bool));
            dalCommSys.Context.IsProvinceMappedWithCountry(provinceCode, countryCode, outputParameter);
            return (bool)outputParameter.Value;
        }

        private City GetCityByName(string name)
        {
            return dalCommSys.Context.GetCityByName(name).Select(p => new City()
            {
                CityID = p.CityID,
                Code = p.Code,
                CountryID = p.CountryID,
                NameEnglish = p.NameEnglish,
                ProvinceID = p.ProvinceID
            }).FirstOrDefault();
        }

        public List<string> GetPhonePrefixes()
        {
            return dalCommSys.Context.GetPhonePrefixes().ToList();
        }

        private Business.ReadModel.PhoneNumber ParsePhoneNumber(string phoneNumber, List<string> phonePrefixes)
        {
            if (string.IsNullOrEmpty(phoneNumber))
                return null;

            var result = new Business.ReadModel.PhoneNumber { Number = phoneNumber };

            if (phonePrefixes == null) return result;

            foreach (string phonePrefix in phonePrefixes)
            {
                if (string.IsNullOrWhiteSpace(phonePrefix))
                    continue;

                if (phoneNumber.StartsWith(phonePrefix))
                {
                    result.Prefix = phonePrefix;
                    result.Number = phoneNumber.Remove(0, phonePrefix.Length).Replace(" ", String.Empty);
                    break;
                }
            }

            return result;
        }

        public byte[] GetInvoiceDocument(int externalReferenceID)
        {            
            using (var invoicesService = new ServiceManager().GetWsInvoicesService())
            {
                var document = invoicesService.PdfBase64(externalReferenceID);
                if (document == null)
                    throw new InvalidOperationException();

                if (!string.IsNullOrEmpty(document.DescrizioneErrore))
                    throw new InvalidOperationException(document.DescrizioneErrore);

                return System.Convert.FromBase64String(document.Valore);                
            }
        }
    }
}