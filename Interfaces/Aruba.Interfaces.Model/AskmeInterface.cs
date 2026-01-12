using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Model
{
    public class AskmeInterface
    {
        private string _username;
        private string _password;
        private string _url;
        private int _timeout = 10 * 1000;


        private const string ApiUrl_Authentication = "/authentication/token/";
        private const string ApiUrl_SearchContact = "/richieste/lista-contatti-azienda-cliente";
        private const string ApiUrl_AddContact = "/utenti/inserisci-contatto/";
        private const string ApiUrl_SearchService = "/domains/serviziCreazioneRichiestaCT/";
        private const string ApiUrl_SearchParrent = "/domains/assetPadre/";
        private const string ApiUrl_GetCompanies = "/domains/aziende/";
        private const string ApiUrl_AddRequest = "/richieste/creazione-richiesta-ct/";

        private RestClient _client;
        private AskmeAuthentication _authInfo;

        public AskmeInterface(string url, string username, string password)
        {
            _url = url;
            if (string.IsNullOrEmpty(_url))
                throw new NullReferenceException("Askme.Url is null");

            _username = username;
            if (string.IsNullOrEmpty(_username))
                throw new NullReferenceException("Askme.Username is null");

            _password = password;
            if (string.IsNullOrEmpty(_password))
                throw new NullReferenceException("Askme.Password is null");
        }
   
        

        public int? GetContactIdByUserCode(string login)
        {            
            var request = GetAuthenticatedRequest(ApiUrl_SearchContact, Method.GET);
            request.AddParameter("matricola", login, ParameterType.GetOrPost);
            var response = _client.Execute(request);              
            
            CheckResponse(response, JsonSerializer.ObjectToString<List<Parameter>>(request.Parameters));

            JObject result = JObject.Parse(response.Content);
            var list = result.SelectToken("data").Children();
            if (list.Count() > 1)
                throw new ArgumentOutOfRangeException("More then one element found");

            if (list.Count() == 0)
                return null;

            return list.First().SelectToken("idUtente").Value<int>();            
        }

        public int? GetServiceIdByServiceCode(int companyId, string serviceCode)
        {
            var request = GetAuthenticatedRequest(ApiUrl_SearchService, Method.GET);
            request.AddParameter("idAzienda", companyId, ParameterType.GetOrPost);
            var response = _client.Execute(request);

            CheckResponse(response, JsonSerializer.ObjectToString<List<Parameter>>(request.Parameters));

            JArray result = JArray.Parse(response.Content);
            return result.Children()
                    .First(j => j.Value<string>("codice") == serviceCode)
                    .SelectToken("id")
                    .Value<int>();
        }

        public int GetParentAssetId(int companyId, int serviceId, string parentCode)
        {
            var request = GetAuthenticatedRequest(ApiUrl_SearchParrent, Method.GET);
            request.AddParameter("idAzienda", companyId, ParameterType.GetOrPost);
            request.AddParameter("idServizio", serviceId, ParameterType.GetOrPost);
            var response = _client.Execute(request);

            CheckResponse(response, JsonSerializer.ObjectToString<List<Parameter>>(request.Parameters));

            JArray result = JArray.Parse(response.Content);
            return result.Children()
                    .First(j => j.Value<string>("codice") == parentCode)
                    .SelectToken("id")
                    .Value<int>();
        }

        public int GetChildAssetId(int companyId, int serviceId, int parentId, string childCode)
        {
            var request = GetAuthenticatedRequest(ApiUrl_SearchParrent, Method.GET);
            request.AddParameter("idAzienda", companyId, ParameterType.GetOrPost);
            request.AddParameter("idServizio", serviceId, ParameterType.GetOrPost);
            request.AddParameter("idAssetPadre", parentId, ParameterType.GetOrPost);
            var response = _client.Execute(request);

            CheckResponse(response, JsonSerializer.ObjectToString<List<Parameter>>(request.Parameters));

            JArray result = JArray.Parse(response.Content);
            return result.Children()
                    .First(j => j.Value<string>("codice") == childCode)
                    .SelectToken("id")
                    .Value<int>();
        }

        public int GetCompanyId(string companyCode)
        {
            var request = GetAuthenticatedRequest(ApiUrl_GetCompanies, Method.GET);
            var response = _client.Execute(request);

            CheckResponse(response, JsonSerializer.ObjectToString<List<Parameter>>(request.Parameters));

            JArray result = JArray.Parse(response.Content);
            return result.Children()
                    .First(j => j.Value<string>("codice") == companyCode)
                    .SelectToken("id")
                    .Value<int>();
        }


        public int GetRequestTypeId(int serviceId, int parentId, int childId, string requestCode)
        {
            var request = GetAuthenticatedRequest(ApiUrl_SearchParrent, Method.GET);
            request.AddParameter("idAssetFiglio", childId, ParameterType.GetOrPost);
            request.AddParameter("idServizio", serviceId, ParameterType.GetOrPost);
            request.AddParameter("idAssetPadre", parentId, ParameterType.GetOrPost);
            var response = _client.Execute(request);

            CheckResponse(response, JsonSerializer.ObjectToString<List<Parameter>>(request.Parameters));

            JArray result = JArray.Parse(response.Content);
            return result.Children()
                    .First(j => j.Value<string>("codice") == requestCode)
                    .SelectToken("id")
                    .Value<int>();
        }

        public int GetPriorityId(int serviceId, int parentId, int childId, int requestId, string priorityCode)
        {
            var request = GetAuthenticatedRequest(ApiUrl_SearchParrent, Method.GET);
            request.AddParameter("idAssetFiglio", childId, ParameterType.GetOrPost);
            request.AddParameter("idServizio", serviceId, ParameterType.GetOrPost);
            request.AddParameter("idAssetPadre", parentId, ParameterType.GetOrPost);
            request.AddParameter("idTipoRichiesta", requestId, ParameterType.GetOrPost);
            var response = _client.Execute(request);

            CheckResponse(response, JsonSerializer.ObjectToString<List<Parameter>>(request.Parameters));

            JArray result = JArray.Parse(response.Content);
            return result.Children()
                    .First(j => j.Value<string>("codice") == priorityCode)
                    .SelectToken("id")
                    .Value<int>();
        }

        public AskmeAddRequestResponse AddRequest(AskmeRequest askmeRequest)
        {
            var request = GetAuthenticatedRequest(ApiUrl_AddRequest, Method.POST);
            var mail = new
            {                
                idAzienda = askmeRequest.CompanyId,
                idUtenteRichiedente = askmeRequest.ContactId,
                codiceCanale = "WEB",
                codServizio = askmeRequest.ServiceCode,
                codAssetRoot = askmeRequest.ParentCode,
                codTipoRichiesta = askmeRequest.RequestTypeCode,
                codPriorita = askmeRequest.PriorityCode,
                oggetto = askmeRequest.Subject,
                descrizione = askmeRequest.Description,
                note = askmeRequest.Note,
                listaSezioniRichiesta = new object[]
                {
                    new
                    {
                        idSezione = 1,
                        listaAttributiSezione = new object[]
                        {
                            new
                            {
                                idAttributo = 1,
                                valoreAttributo = askmeRequest.ServiceName
                            },
                            new
                            {
                                idAttributo = 7,
                                valoreAttributo = askmeRequest.ServiceCategory
                            }
                        }
                    }
                }
            };

            var serializedRequest = JsonConvert.SerializeObject(mail);
            request.AddParameter("application/json", serializedRequest, ParameterType.RequestBody);
            var response = _client.Execute(request);

            CheckResponse(response, serializedRequest);

            JObject result = JObject.Parse(response.Content);
            return new AskmeAddRequestResponse
            {
                RequestId = result.SelectToken("idRichiesta").Value<int>(),
                TicketId = result.SelectToken("idTicket").Value<int?>()
            };                
        }


        public int AddContact(AskmeCustomerInfo askmeCustomer)
        {
            var request = GetAuthenticatedRequest(ApiUrl_AddContact, Method.POST);
            var contact = new
            {
                nome = askmeCustomer.Name,
                cognome = askmeCustomer.Surname,
                matricola = askmeCustomer.Login,
                azienda = new { id = askmeCustomer.CompanyId },
                flagContattoEsterno = "N",
                codiceFiscale = askmeCustomer.FiscalCode,
                telefono = askmeCustomer.PhoneNumber,
                cellulare = askmeCustomer.MobileNumber,
                fax = askmeCustomer.Fax,
                mail = askmeCustomer.Email,
                indirizzo = askmeCustomer.Address,
                cap = askmeCustomer.ZipCode,
                comune = askmeCustomer.City,
                provincia = askmeCustomer.Province
            };
            var serializedRequest = JsonConvert.SerializeObject(contact);

            request.AddParameter("application/json", serializedRequest, ParameterType.RequestBody);
            var response = _client.Execute(request);

            CheckResponse(response, serializedRequest);

            JObject result = JObject.Parse(response.Content);
            return result.SelectToken("idUtente").Value<int>();            
        }

        private AskmeAuthentication Authenticate()
        {
            if (_authInfo == null)
            {
                _client = new RestClient(_url);
                _client.Authenticator = new HttpBasicAuthenticator(_username, _password);
                _client.Timeout = _timeout;
                var request = new RestRequest(ApiUrl_Authentication, Method.GET);
                request.Timeout = _timeout;
                var response = _client.Execute(request);
                                
                CheckResponse(response, null);

                JObject result = JObject.Parse(response.Content);
                _authInfo = new AskmeAuthentication
                {
                    Token = result.SelectToken("token").Value<string>(),
                    SessionID = result.SelectToken("sessionId").Value<string>()
                };
            }
            return _authInfo;
        }
        

        private RestRequest GetAuthenticatedRequest(string url, Method method)
        {
            var auth = Authenticate();
            var request = new RestRequest(url, method);
            request.Timeout = _timeout;
            request.AddHeader("X-CSRF-TOKEN", (string)auth.Token);
            request.AddCookie("JSESSIONID", (string)auth.SessionID);

            return request;
        }
        
        private void CheckResponse(IRestResponse response, string serializedRequest)
        {
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
                throw new WorkflowOperationException(FormatGeneric(MessageCodesNotification.ERR_ASKMENOTIFICATION_REQUEST_FAILED, serializedRequest, response));            
        }

        private string FormatException(Exception ex)
        {
            return ex == null ? 
                null : ex.InnerException == null ?  ex.Message : string.Format("Exception: {0}. InnerException: {1}", ex.Message, ex.InnerException.Message);
        }

        private  MessageCode FormatGeneric(MessageCode messageCode, string serializedRequest, IRestResponse response)
        {
            string message = string.Format("StatusCode: {0}; StatusDescription: {1}; ErrorMessage: {2}; Request: {3}; ErrorException: {4}; Content: {5}" , response.StatusCode, response.StatusDescription, response.ErrorMessage, serializedRequest, FormatException(response.ErrorException), response.Content);

            return new MessageCode(messageCode.Code, message, messageCode.MessageType);
        }

        private class AskmeAuthentication
        {
            public string Token { get; set; }
            public string SessionID { get; set; }
        }              

    }

    public class AskmeAddRequestResponse
    {
        public int RequestId { get; set; }
        public int? TicketId { get; set; }
    }

    public class AskmeCustomerInfo
    {
        public string Login { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }        
        public int CompanyId { get; set; }
        public string FiscalCode { get; set; }
        public string PhoneNumber { get; set; }
        public string MobileNumber { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int ZipCode { get; set; }
        public string City { get; set; }
        public string Province { get; set; }
    }

    public class AskmeRequest
    {
        public int CompanyId { get; set; }
        public int ContactId { get; set; }
        public string ServiceCode { get; set; }
        public string ParentCode { get; set; }
        public string RequestTypeCode { get; set; }
        public string PriorityCode { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string Note { get; set; }
        public string ServiceName { get; set; }
        public string ServiceCategory { get; set; }
    }
}
