//using DTO = Aruba.Business.DTO;
//using Aruba.Interfaces.Common;
//using Aruba.Technorail.DAL;
//using System;
//using System.Net.Http;
//using System.Configuration;
//using System.Net.Http.Headers;

using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using DTO = Aruba.Business.DTO;

namespace Aruba.Interfaces.Model
{
    public class INVOICE_ModelInterface : ModelInterfaceBase
    {
        ArubaTechnorailDAL technorailDal = new ArubaTechnorailDAL();

        public INVOICE_ModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public bool SetInvoicingData(DTO.SetInvoicingDataRequestInternal request)
        {
            using (HttpClient client = new HttpClient())
            {
                var eInvoicingSystemUri = ConfigurationManager.AppSettings["ArubaInvoicingSystemUri"];
                client.BaseAddress = new Uri(eInvoicingSystemUri);

                // Add an Accept header for JSON format.
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (!string.IsNullOrWhiteSpace(request.CorrelationID))
                {
                    client.DefaultRequestHeaders.Add("X-CorrelationID", request.CorrelationID);
                }

                using (HttpResponseMessage response = client.PostAsJsonAsync("api/Invoice/SetInvoicingData", request).Result)
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        var error = response.Content.ReadAsStringAsync().Result;
                        throw new WorkflowOperationException(MessageCodesInvoice.ERR_SETINVOICEINGDATA.AddPar((int)response.StatusCode, error, string.Format("{0}{1}", eInvoicingSystemUri, "api/Invoice/SetInvoicingData")));
                    }
                    return true;
                }
            }
        }        

        public bool SetInvoicingData(DTO.SetCustomerAreaInvoiceDataRequest requestData)
        {
            DTO.SetInvoicingDataRequestInternal request = new DTO.SetInvoicingDataRequestInternal();

            //Get Anagraphic Data
            var invoiceReadModel = new INVOICE_ReadModelInterface(UserContext);

            //Get Current InvoiceData
            var invoiceData = invoiceReadModel.GetRejectedInvoiceData(requestData.InvoiceId);

            request.InvoiceData = new DTO.InvoiceData();
            request.IDInvoiceDataPrevious = requestData.InvoiceId;
            request.InvoiceData.CustomerType = requestData.CustomerType;
            request.InvoiceData.LoginType = invoiceData.InvoiceData.LoginType;
            request.InvoiceData.IDServiceGroup = invoiceData.InvoiceData.IDServiceGroup;
            request.InvoiceData.Login = requestData.Login;
            request.InvoiceData.IDCompany = requestData.IDCompany;

            request.Services = new List<DTO.InvoiceDataService>();
            invoiceData.Services.ForEach(s => request.Services.Add(
                new DTO.InvoiceDataService
                {
                    IdService = s.IDService,
                    ServiceType = (DTO.Enums.InvoiceServiceType)s.IDServiceType,
                    ServiceDescription = s.ServiceDescription
                })
            );

            request.InvoiceData.Address = requestData.Address;
            request.InvoiceData.BusinessName = requestData.BusinessName;
            request.InvoiceData.City = requestData.City;
            request.InvoiceData.Email = requestData.Email;
            request.InvoiceData.Firstname = requestData.Firstname;
            request.InvoiceData.FiscalCode = requestData.FiscalCode;
            request.InvoiceData.Phone = requestData.Phone;
            request.InvoiceData.Fax = requestData.Fax;
            request.InvoiceData.Cell = requestData.Mobile;
            request.InvoiceData.PostalCode = requestData.PostalCode;
            request.InvoiceData.Province = requestData.ProvinceCode;
            request.InvoiceData.State = requestData.CountryCode;
            request.InvoiceData.Surname = requestData.Surname;
            request.InvoiceData.VatCode = requestData.VatCode;
            request.InvoiceData.HouseNumber = requestData.HouseNumber;


            request.AppName = requestData.AppName;
            request.ClientIP = requestData.ClientIP;
            request.Operator = requestData.Operator;

            switch (requestData.InvoiceType)
            {
                case InvoiceType.InvoicePec:
                    request.InvoiceData.SdiCode = null;
                    request.InvoiceData.InvoicePec = requestData.InvoiceTypeValue;
                    break;

                case InvoiceType.SdiCode:
                    request.InvoiceData.InvoicePec = null;
                    request.InvoiceData.SdiCode = requestData.InvoiceTypeValue;
                    break;

                case InvoiceType.Nothing:
                    request.InvoiceData.InvoicePec = null;
                    request.InvoiceData.SdiCode = null;
                    break;
            }

            return SetInvoicingData(request);
        }


    }
}
