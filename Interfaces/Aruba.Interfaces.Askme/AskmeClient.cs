using Aruba.Interfaces.Askme.Models;
using Enyim.Caching;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Aruba.Interfaces.Askme
{
	public class AskmeClient
	{
		private string _username;
		private string _password;
		private string _url;
        private int _timeout;
        private int _cacheExpired;
		private string _sectionName, _productTypeKey, _productNameKey;
        private const string _authCacheKey = "AskmeAuthenticationCacheKey";
        private const string _csrfTokenKey = "X-CSRF-TOKEN";
        private const string _sessionIdKey = "JSESSIONID";


        private RestClient _client;
		private AskmeAuthentication _authInfo;

        public AskmeClient(string url, string username, string password, string cacheExpired, string requestTimeout)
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

            if (string.IsNullOrEmpty(cacheExpired) || !int.TryParse(cacheExpired, out _cacheExpired))
                _cacheExpired = 30;

            if (string.IsNullOrEmpty(requestTimeout) || !int.TryParse(requestTimeout, out _timeout))
                _timeout = 50 * 1000;
        }

		public AskmeClient(string url, string username, string password, string sectionName, string productTypeKey, string productNameKey, string cacheExpired, string requestTimeout)
			: this(url, username, password, cacheExpired, requestTimeout)
		{
			if (string.IsNullOrEmpty(sectionName))
				throw new NullReferenceException("Askme.GroupName is null");
			_sectionName = sectionName;
			if (string.IsNullOrEmpty(productTypeKey))
				throw new NullReferenceException("Askme.ProductTypeKey is null");
			_productTypeKey = productTypeKey;
			if (string.IsNullOrEmpty(productNameKey))
				throw new NullReferenceException("Askme.ProductNameKey is null");
			_productNameKey = productNameKey;
		}

		public AskmeUser GetUserByUserCode(string login)
		{
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_SearchContact, Method.GET);
			request.AddParameter("matricola", login, ParameterType.GetOrPost);
            var response = ExecuteRequest(request);

			CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));

			JObject result = JObject.Parse(response.Content);
			var list = result.SelectToken("data").Children();
			if (list.Count() > 1)
				throw new ArgumentOutOfRangeException("More then one element found");

			if (list.Count() == 0)
				return null;

			return AskmeHelperMethods.GetAskmeUser(list.First());            
		}

		public string GetUploadId()
		{
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_GetUploadId, Method.GET);
			var response = ExecuteRequest(request);

			CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));

			return response.Content.Replace("\"", "");            
		}

		public int GetServiceIdByServiceCode(int companyId, string serviceCode)
		{
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_SearchService, Method.GET);
			request.AddParameter("idAzienda", companyId, ParameterType.GetOrPost);
			var response = ExecuteRequest(request);

			CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));

			JArray result = JArray.Parse(response.Content);
			return result.Children()
					.First(j => j.Value<string>("codice") == serviceCode)
					.SelectToken("id")
					.Value<int>();
		}

		public int GetParentAssetId(int companyId, int serviceId, string parentCode)
		{
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_SearchParrent, Method.GET);
			request.AddParameter("idAzienda", companyId, ParameterType.GetOrPost);
			request.AddParameter("idServizio", serviceId, ParameterType.GetOrPost);
			var response = ExecuteRequest(request);

			CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));

			JArray result = JArray.Parse(response.Content);
			return result.Children()
					.First(j => j.Value<string>("codice") == parentCode)
					.SelectToken("id")
					.Value<int>();
		}

		public int GetChildAssetId(int companyId, int serviceId, int parentId, string childCode)
		{
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_SearchParrent, Method.GET);
			request.AddParameter("idAzienda", companyId, ParameterType.GetOrPost);
			request.AddParameter("idServizio", serviceId, ParameterType.GetOrPost);
			request.AddParameter("idAssetPadre", parentId, ParameterType.GetOrPost);
			var response = ExecuteRequest(request);

			CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));

			JArray result = JArray.Parse(response.Content);
			return result.Children()
					.First(j => j.Value<string>("codice") == childCode)
					.SelectToken("id")
					.Value<int>();
		}

		public int GetCompanyId(string companyCode)
		{
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_GetCompanies, Method.GET);
			var response = ExecuteRequest(request);

			CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));

			JArray result = JArray.Parse(response.Content);
			return result.Children()
					.First(j => j.Value<string>("codice") == companyCode)
					.SelectToken("id")
					.Value<int>();
		}

		public int GetRequestTypeId(int companyId, int serviceId, int parentId, string requestCode)
		{
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_RequestType, Method.GET);
			//request.AddParameter("idAssetFiglio", childId, ParameterType.GetOrPost);
			//request.AddParameter("idAzienda", companyId, ParameterType.GetOrPost);
			request.AddParameter("idServizio", serviceId, ParameterType.GetOrPost);
			request.AddParameter("idAssetPadre", parentId, ParameterType.GetOrPost);
			var response = ExecuteRequest(request);

			CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));

			JArray result = JArray.Parse(response.Content);
			return result.Children()
					.First(j => j.Value<string>("codice") == requestCode)
					.SelectToken("id")
					.Value<int>();
		}

		public int GetPriorityId(int serviceId, int parentId, int childId, int requestId, string priorityCode)
		{
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_SearchParrent, Method.GET);
			request.AddParameter("idAssetFiglio", childId, ParameterType.GetOrPost);
			request.AddParameter("idServizio", serviceId, ParameterType.GetOrPost);
			request.AddParameter("idAssetPadre", parentId, ParameterType.GetOrPost);
			request.AddParameter("idTipoRichiesta", requestId, ParameterType.GetOrPost);
			var response = ExecuteRequest(request);

			CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));

			JArray result = JArray.Parse(response.Content);
			return result.Children()
					.First(j => j.Value<string>("codice") == priorityCode)
					.SelectToken("id")
					.Value<int>();
		}

		public AskmeRequest GetRequest(string userName, int requestId)
		{
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_GetRequest, Method.GET);
			request.AddParameter("requestId", requestId, ParameterType.UrlSegment);
			request.AddParameter("richiedenteMatricola", userName, ParameterType.GetOrPost);
			var response = ExecuteRequest(request);

			CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));

			JObject result = JObject.Parse(response.Content);

			return AskmeHelperMethods.MapRequestFromDetail(result, _sectionName, _productNameKey, _productTypeKey);
		}

        public List<AskmeRequest> GetRequestFromList(string userName, int requestId)
        {
            var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_GetRequestList, Method.GET);
            request.AddParameter("idRichiesta", requestId, ParameterType.GetOrPost);
            request.AddParameter("richiedenteMatricola", userName, ParameterType.GetOrPost);
            request.AddParameter("attributi", true, ParameterType.GetOrPost);
            var response = ExecuteRequest(request);

            CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));

            JObject result = JObject.Parse(response.Content);
            var list = result.SelectToken("data")
                        .Children()
                        .Select(s => AskmeHelperMethods.MapRequestFromList(s, _sectionName, _productNameKey, _productTypeKey))
                        .ToList();

            if (list.Count() == 0)
                return null;

            return list;
        }

		public List<AskmeRequest> GetRequests(string userName)
		{
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_GetRequestList, Method.GET);
			request.AddParameter("richiedenteMatricola", userName, ParameterType.GetOrPost);
			request.AddParameter("attributi", true, ParameterType.GetOrPost);
			var response = ExecuteRequest(request);

			CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));

			JObject result = JObject.Parse(response.Content);
			var list = result.SelectToken("data")
						.Children()
						.Select(s => AskmeHelperMethods.MapRequestFromList(s, _sectionName, _productNameKey, _productTypeKey))
						.ToList();

			if (list.Count() == 0)
				return null;

			return list;
		}


		public AskmeRequestAttribute GetAttributes(int serviceId, int parentId, int requestTypeId, string eventParameterType)
		{
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_GetRequestAttributes, Method.GET);
			request.AddParameter("idServizio", serviceId, ParameterType.QueryString);
			request.AddParameter("idAssetPadre", parentId, ParameterType.QueryString);
			request.AddParameter("idTipoRichiesta", requestTypeId, ParameterType.QueryString);
			request.AddParameter("tipoEventoDaParametro", eventParameterType, ParameterType.QueryString);
			var response = ExecuteRequest(request);

			CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));

			JArray result = JArray.Parse(response.Content);
			return AskmeHelperMethods.GetProductInfo(result, _sectionName, _productNameKey, _productTypeKey);
		}

		public AskmeFileContent GetAttachment(int requestId, int fileId, string fileName)
		{
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_GetAttachment, Method.GET);
			request.AddParameter("requestId", requestId, ParameterType.UrlSegment);
			request.AddParameter("fileId", fileId, ParameterType.UrlSegment);
			request.AddParameter("filename", fileName, ParameterType.UrlSegment);
			var response = ExecuteRequest(request);
            CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));
            var data = _client.DownloadData(request);
            if (data == null || data.Length < 1)
                throw new InvalidOperationException("Invalid file content length");
            return new AskmeFileContent
			{
				Body = data,
				Encoding = response.ContentEncoding,
				Length = response.ContentLength,
				Type = response.ContentType
			};
		}

		public string UploadFile(AskmeUploadFile fileModel)
		{
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_UploadFile, Method.POST);

			request.AddHeader("Content-Type", "multipart/form-data");
			request.AddFile("upfile", fileModel.File, fileModel.Name);
			request.AddParameter("uploadId", fileModel.UploadId, ParameterType.RequestBody);

			var response = ExecuteRequest(request);

			CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));
			return response.Content.Replace("\"", "");
		}        

		public int AddSupportRequest(AskmeAddRequest askmeRequest, AskmeRequestAttribute attributes, bool sendMail = true)
		{
			object[] listaSezioniRichiesta = null;
            object mail = null;

            if (attributes != null)
			{
				listaSezioniRichiesta = new object[]
				{
					new
					{
						idSezione = attributes.SecionId,
						listaAttributiSezione = new object[]
						{
							new
							{
								idAttributo = attributes.ProductNameAttrId,
								valoreAttributo = askmeRequest.ProductName
							},
							new
							{
								idAttributo = attributes.ProductTypeAttrId,
								valoreAttributo = askmeRequest.ProductType
							}
						}
					}
				};
			}
            if (!string.IsNullOrEmpty(askmeRequest.NotificationEmail))
            {
                mail = new
                {
                    eseguiInvio = sendMail,
                    indirizzoEmail = askmeRequest.NotificationEmail
                };
            }
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_AddRequest, Method.POST);
			var supportRequest = new
			{
				idAzienda = askmeRequest.CompanyId,
				idUtenteRichiedente = askmeRequest.ContactId,
				codiceCanale = askmeRequest.Canal,
				codServizio = askmeRequest.ServiceCode,
				codAssetRoot = askmeRequest.ParentCode,
				codTipoRichiesta = askmeRequest.RequestTypeCode,
				codPriorita = askmeRequest.PriorityCode,
				oggetto = askmeRequest.Subject,
				descrizione = askmeRequest.Description,
				note = string.Empty, //askmeRequest.Note,
				idUpload = askmeRequest.UploadId,
				nomeAllegati = askmeRequest.Attachments,
                notificaCreatore = mail,
                listaSezioniRichiesta = listaSezioniRichiesta
			};

            var serializedRequest = JsonConvert.SerializeObject(supportRequest);
			request.AddParameter("application/json", serializedRequest, ParameterType.RequestBody);
			var response = ExecuteRequest(request);

            CheckResponse(response, serializedRequest);

			JObject result = JObject.Parse(response.Content);
			return result.SelectToken("idRichiesta").Value<int>();
		}

        //public bool EditSupportRequest(SupportRequestDetails askmeRequest)
        //{
        //    bool r = false;
        //    var supportRequest = new
        //    {
        //        idAzienda = askmeRequest.CompanyId,
        //        idUtenteRichiedente = askmeRequest.ContactId,
        //        codiceCanale = askmeRequest.Canal,
        //        codServizio = askmeRequest.ServiceCode,
        //        codAssetRoot = askmeRequest.ParentCode,
        //        codTipoRichiesta = askmeRequest.RequestTypeCode,
        //        codPriorita = askmeRequest.PriorityCode,
        //        oggetto = askmeRequest.Subject,
        //        descrizione = askmeRequest.Description,
        //        note = askmeRequest.Note,
        //        idUpload = askmeRequest.UploadId,
        //        nomeAllegati = askmeRequest.Attachments,
        //        notificaCreatore = mail,
        //        listaSezioniRichiesta = listaSezioniRichiesta
        //    };
        //    var serializedRequest = JsonConvert.SerializeObject(supportRequest);
        //    request.AddParameter("application/json", serializedRequest, ParameterType.RequestBody);
        //    var response = _client.Execute(request);

        //    CheckResponse(response, serializedRequest);
        //    r = true;
        //    return r;
        //}

        public bool AddComment(AskmeAddComment askmeComment)
		{            
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_AddComment, Method.POST);
			request.AddParameter("requestId", askmeComment.RequestId, ParameterType.UrlSegment);
			var comment = new
			{
				idAutoreCommento = askmeComment.UserId,
				note = askmeComment.Note,
				nomeAllegati = askmeComment.Attachments,
				sollecito = false,
				idUpload = askmeComment.UploadId
			};

			var serializedRequest = JsonConvert.SerializeObject(comment);

			request.AddParameter("application/json", serializedRequest, ParameterType.RequestBody);
			var response = ExecuteRequest(request);

			CheckResponse(response, serializedRequest);

			JObject result = JObject.Parse(response.Content);
			return Boolean.Parse(result.SelectToken("esitoInserimento").Value<string>());
		}

        public bool CommentoFornitore(AskmeAddComment askmeComment)
        {
            var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_CommentoFornitore, Method.POST);
            request.AddParameter("requestId", askmeComment.RequestId, ParameterType.UrlSegment);
            var comment = new
            {
                idAutoreCommento = askmeComment.UserId,
                note = askmeComment.Note,
                nomeAllegati = askmeComment.Attachments,
                sollecito = false,
                idUpload = askmeComment.UploadId
            };

            var serializedRequest = JsonConvert.SerializeObject(comment);

            request.AddParameter("application/json", serializedRequest, ParameterType.RequestBody);
            var response = ExecuteRequest(request);

            CheckResponse(response, serializedRequest);

            JObject result = JObject.Parse(response.Content);
            return Boolean.Parse(result.SelectToken("esitoInserimento").Value<string>());
        }

        public bool Reactivate(AskmeReactivate askmeReactiate)
        {
            var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_Reactivate, Method.POST);
            var reactivate = new
            {
                idRichiesta = askmeReactiate.RequestId,
                note = askmeReactiate.Note,
                nomeAllegati = askmeReactiate.Attachments,
                idUpload = askmeReactiate.UploadId                
            };

            var serializedRequest = JsonConvert.SerializeObject(reactivate);

            request.AddParameter("application/json", serializedRequest, ParameterType.RequestBody);
            var response = ExecuteRequest(request);

            CheckResponse(response, serializedRequest);

            JObject result = JObject.Parse(response.Content);
            return Boolean.Parse(result.SelectToken("esitoRiattivazione").Value<string>());
        }

		public AskmeUser AddContact(AskmeAddUser askmeCustomer)
		{
			var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_AddContact, Method.POST);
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
			var response = ExecuteRequest(request);

			CheckResponse(response, serializedRequest);

			JObject result = JObject.Parse(response.Content);
			return AskmeHelperMethods.GetAskmeUser(result);
		}

		private AskmeAuthentication Authenticate()
		{
            if (_client == null)
            {
                _client = new RestClient(_url);
                _client.Authenticator = new HttpBasicAuthenticator(_username, _password);
                _client.Timeout = _timeout;
            }

            if (_authInfo == null)
                _authInfo = ExternalCacheManager.GetCache<AskmeAuthentication>(_authCacheKey);

            if (_authInfo == null)
			{
				
				var request = new RestRequest(AskmeRestUrls.ApiUrl_Authentication, Method.GET);
				request.Timeout = _timeout;
				var response = _client.Execute(request);

				CheckResponse(response, null);

				JObject result = JObject.Parse(response.Content);
				_authInfo = new AskmeAuthentication
				{
					Token = result.SelectToken("token").Value<string>(),
					SessionID = result.SelectToken("sessionId").Value<string>()
				};
                ExternalCacheManager.SetCache<AskmeAuthentication>(_authCacheKey, _authInfo, TimeSpan.FromMinutes(_cacheExpired));
            }
			return _authInfo;
		}

        private void InvalidateAuthenticationCache()
        {
            _authInfo = null;
            ExternalCacheManager.InvalidateCache(_authCacheKey);
        }
        private void RemoveAuthentication(IRestRequest request)
        {
            request.RemoveHeader(_csrfTokenKey);
            request.RemoveHeader(_sessionIdKey);
        }

        private void AddAuthentication(IRestRequest request)
        {
            var auth = Authenticate();
            request.AddHeader(_csrfTokenKey, auth.Token);
            request.AddCookie(_sessionIdKey, auth.SessionID);
        }

        private RestRequest GetAuthenticatedRequest(string url, Method method)
		{
            var request = new RestRequest(url, method)
            {
                Timeout = _timeout
            };

            AddAuthentication(request);

            return request;
		}

        private IRestResponse ExecuteRequest(IRestRequest request)
        {
            var response = _client.Execute(request);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized
                && request.Parameters.Any(parameter => parameter.Name == _csrfTokenKey || parameter.Name == _sessionIdKey))
            {
                InvalidateAuthenticationCache();
                RemoveAuthentication(request);
                AddAuthentication(request);

                response = _client.Execute(request);
            }

            return response;
        }

        private void CheckResponse(IRestResponse response, string serializedRequest)
		{
			if (response.StatusCode != System.Net.HttpStatusCode.OK)
				throw new AskmeOperationException(serializedRequest, response);
		}

        public void PresaInCarico(int askmeRequestId, int userId)
        {
            #region example
            /*
             {
  "idImpatto": 0,
  "idProblemiAss": [
    0
  ],
  "idRichiesta": 0,
  "idUpload": "string",
  "idUtente": 0,
  "listaSezioniRichiesta": [
    {
      "codice": "string",
      "descrizione": "string",
      "ereditata": true,
      "idSezione": 0,
      "listaAttributiSezione": [
        {
          "codiceAttributo": "string",
          "codiceAttributoPadre": "string",
          "codiceSezione": "string",
          "codiceSezionePadre": "string",
          "commLabel": "string",
          "commObbligatorio": "string",
          "commento": "string",
          "commentoAttributo": "string",
          "ctrlPresente": true,
          "descrizione": "string",
          "dipIdAttributoParent": 0,
          "dipPresente": true,
          "estensioneJavascript": "string",
          "idAttributo": 0,
          "label": "string",
          "lunghMax": 0,
          "lunghMin": 0,
          "obbligatorio": "string",
          "tipoInput": "string",
          "tipoValore": "string",
          "valoreAttributo": "string",
          "valoreDef": "string",
          "valoreMax": 0,
          "valoreMin": 0,
          "valori": [
            {
              "classeCss": "string",
              "codice": "string",
              "descrizione": "string",
              "id": 0,
              "nome": "string"
            }
          ],
          "visibile": true
        }
      ],
      "nome": "string"
    }
  ],
  "nomeAllegati": [
    "string"
  ],
  "note": "string",
  "notificaCreatore": {
    "eseguiInvio": true,
    "indirizzoEmail": "string"
  },
  "notificaEsterna": {
    "eseguiInvio": true,
    "indirizzoEmail": "string"
  },
  "notificaRichiedente": {
    "eseguiInvio": true,
    "indirizzoEmail": "string"
  }
}
             */
            #endregion
            var req = new
            {
                idRichiesta = askmeRequestId,
                idUtente = userId,
                notificaCreatore = new
                {
                    eseguiInvio = false
                },
                notificaEsterna = new
                {
                    eseguiInvio = false
                },
                notificaRichiedente = new
                {
                    eseguiInvio = false
                }
            };
            var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_PresaInCarico, Method.POST);
            var serializedRequest = JsonConvert.SerializeObject(req);
            request.AddParameter("application/json", serializedRequest, ParameterType.RequestBody);
            var response = ExecuteRequest(request);
            CheckResponse(response, serializedRequest);
        }

        public void Assegnazione(int askmeRequestId, int userId)
        {
            #region example
            /*
             {
  "dataScadenzaAssDate": "2018-03-28T07:58:11.434Z",
  "durataAss": 0,
  "idRichiesta": 0,
  "idUtenteAssegnatario": 0,
  "idUtenteAssegnatore": 0,
  "noteAss": "string"
}
             */
            #endregion
            var req = new
            {
                idRichiesta = askmeRequestId,
                idUtenteAssegnatario = userId
            };
            var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_Assegnazione, Method.POST);
            var serializedRequest = JsonConvert.SerializeObject(req);
            request.AddParameter("application/json", serializedRequest, ParameterType.RequestBody);
            var response = ExecuteRequest(request);
            CheckResponse(response, serializedRequest);
        }

        public void Sospensione(int askmeRequestId, string nota, string email)
        {
            #region example
            /*{
  "flagAttesaChiusura": true,
  "idRichiesta": 0,
  "idTicketSosp": 0,
  "idUpload": "string",
  "idUtente": 0,
  "nomeAllegati": [
    "string"
  ],
  "note": "string",
  "notificaCreatore": {
    "eseguiInvio": true,
    "indirizzoEmail": "string"
  },
  "notificaEsterna": {
    "eseguiInvio": true,
    "indirizzoEmail": "string"
  },
  "notificaRichiedente": {
    "eseguiInvio": true,
    "indirizzoEmail": "string"
  }
}*/
            #endregion
            //var mail = new
            //{
            //    eseguiInvio = true,
            //    indirizzoEmail = "teststaging@staff.aruba.it"
            //}
            var req = new
            {
                idRichiesta = askmeRequestId,
                note = nota,
                notificaRichiedente = new
                {
                    eseguiInvio = true,
                    indirizzoEmail = email
                }
            };
            var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_Sospensione, Method.POST);
            var serializedRequest = JsonConvert.SerializeObject(req);
            request.AddParameter("application/json", serializedRequest, ParameterType.RequestBody);
            var response = ExecuteRequest(request);
            CheckResponse(response, serializedRequest);
        }

        public void Chiusura(int idRichiesta, bool esitoInvioMail, bool esitoChiusuraRichiesta)
        {
            /*
             https://supporto.aruba.it/Askme/swagger-ui.html#!/richieste45rest45controller/chiusuraRichiestaUsingPOST
              "esitoChiusuraRichiesta": true,
  "esitoInvioMail": true,
  "idRichiesta": 0*/
            var req = new
            {
                idRichiesta,
                esitoInvioMail,
                esitoChiusuraRichiesta
            };
            var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_ChiusuraRichiesta, Method.POST);
            var serializedRequest = JsonConvert.SerializeObject(req);
            request.AddParameter("application/json", serializedRequest, ParameterType.RequestBody);
            var response = ExecuteRequest(request);
            CheckResponse(response, serializedRequest);
        }

        public AskmeUser GetAdminByCode(string login)
        {
            var request = GetAuthenticatedRequest(AskmeRestUrls.ApiUrl_SearchAdmin, Method.GET);
            //request.AddParameter("matricola", login, ParameterType.GetOrPost);
            var response = ExecuteRequest(request);

            CheckResponse(response, JsonConvert.SerializeObject(request.Parameters));

            JObject result = JObject.Parse(response.Content);
            var list = result.SelectToken("data").Children();
            if (list.Count() > 1)
                throw new ArgumentOutOfRangeException("More then one element found");

            if (list.Count() == 0)
                return null;

            return AskmeHelperMethods.GetAskmeUser(list.First());
        }
    }
}