using Aruba.Business.DTO;
using Aruba.Business.DTO.ESecurity;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly3;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders
{
    public class DocFly3Session : IDocFlySession
    {
        private const string MediaType = "application/json";

        private readonly DocFlyProvisioningService service;
        private readonly string authToken;
        private bool isSignedIn;
        private readonly string uriV3;
        private readonly string xChannel;

        public DocFly3Session(DocFlyProvisioningService service)
        {
            //Gestione TLS
            ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

            this.service = service;
            var signInResponse = SignIn();

            if (signInResponse != null && signInResponse.access_token != null)
            {
                authToken = signInResponse.access_token;
                xChannel = signInResponse.channels.Count() > 0 ? signInResponse.channels[0] : null;
            }
            isSignedIn = !string.IsNullOrWhiteSpace(authToken);

            if (!isSignedIn)
            {
                var errMsg = "Unable to sign into DocFly API service: No auth error information available.";
                throw new InvalidOperationException(errMsg);
            }

            Trace.WriteLine("Signed in to DocFly service.");
            uriV3 = service.uri + "api/v2/base";
        }

        #region Properties

        public string AuthToken => authToken;
        public bool IsSignedIn => isSignedIn;

        #endregion

        #region Public

        /// <summary>
        /// SWMP-6392: la chiamata di creazione del DocFly2 diventa la sequenza di 3 chiamate su DocFly3, le quali devono andare tutte a buon fine per registrare correttamente la nuova utenza:
        /// 1. /base/user/create
        /// 2. /base/service/contractdata: questa chiamate restituisce i campi userId e serviceId che devono essere usati per la chiamata successiva
        /// 3. /base/service/archives
        /// </summary>
        public CreateUserResponse CreateUser(CreateUserRequest request)
        {
            string serviceId;
            DocFly3Response<BaseServiceArchivesData> response;

            try
            {
                // 1. Chiamata a /base/user/create
                BaseUserCreate(request);
                // 2. Chiamata a /base/service/contractdata
                serviceId = BaseServiceContractData(request);
                // 3. Chiamata a /base/service/archives
                response = BaseServiceArchives(request, serviceId);

                return response.ToCreateUserResponseDF2(request);
            }
            catch (Exception e)
            {
                return e.ToCreateUserResponseDF2(request);
            }
        }

        /// <summary>
        /// La chiamata /private/infoAzienda di DocFly2 viene sostituita dalla chiamata /base/user/details in DocFly3
        /// </summary>
        public GetInfoAziendaResponse GetInfoAzienda(GetInfoAziendaRequest request)
        {
            return getUserDetails(request.username).ToGetInfoAziendaResponseDF2();
        }

        /// <summary>
        /// La chiamata /getQuotaProduttore di DocFly2 viene sostituita dalla chiamata /base/user/archives in DocFly3
        /// </summary>
        public DocFlyResponseResult<QuotaResponse> GetQuota(UsernameRequest request)
        {
            string apiUrl = uriV3 + "/user/archives";
            DocFly3Response<BaseUserDetailsData> userDetails = getUserDetails(request.Username);
            DocFly3Response<BaseUserArchivesData> response;
            StringContent content = new StringContent(JsonSerializer.ObjectToString(request.ToBaseUserArchivesRequestDF3()), Encoding.UTF8, MediaType);

            using (HttpClient httpClient = MakeHttpClient())
            {
                addAuthToken(httpClient, content);
                using (HttpResponseMessage httpResponse = httpClient.PostAsync(apiUrl, content).Result)
                {
                    string json = httpResponse.Content.ReadAsStringAsync().Result;
                    response = JsonSerializer.StringToObject<DocFly3Response<BaseUserArchivesData>>(json);
                    if (response == null && json != null)
                    {
                        throw new ApplicationException($"DocFly3: error decoding response, Raw text: '{json}'");
                    }
                    if (response.errors.IsNotEmpty())
                    {
                        throw new ApplicationException($"DocFly3: error(s) in /base/user/archives call: {string.Join<Error>(",", response.errors)}");
                    }
                }
            }

            return response.ToGetQuotaResponseDF2(userDetails);
        }

        /// <summary>
        /// La chiamata /updateDataServizio di DocFly2 viene sostituita dalla chiamata /base/users/update in DocFly3
        /// </summary>
        public DocFlyResponseResult<GenericResponse> SetExpirationDate(ExpirationDateRequest request)
        {
            string apiUrl = uriV3 + "/users/update";
            DocFly3Response<BaseUserDetailsData> response;
            var userDetails = getUserDetails(request.Username);
            StringContent content = new StringContent(JsonSerializer.ObjectToString(request.ToBaseUsersUpdateRequestDF3(userDetails.data.owner.userId)), Encoding.UTF8, MediaType);

            using (var httpClient = MakeHttpClient())
            {
                addAuthToken(httpClient, content);
                using (HttpResponseMessage httpResponse = httpClient.PostAsync(apiUrl, content).Result)
                {
                    string json = httpResponse.Content.ReadAsStringAsync().Result;
                    response = JsonSerializer.StringToObject<DocFly3Response<BaseUserDetailsData>>(json);
                }
            }

            return response.ToSetExpirationDateResponseDF2();
        }

        /// <summary>
        /// La chiamata /updateQuotaProduttore di DocFly2 viene sostituita dalla chiamata /base/users/update in DocFly3
        /// </summary>
        public DocFlyResponseResult<SetQuotaResponse> SetQuota(SetQuotaRequest request)
        {
            string apiUrl = uriV3 + "/users/update";
            DocFly3Response<BaseUserDetailsData> response;
            var userDetails = getUserDetails(request.Username);
            // In DF2 è passato l'incremento di quota, in DF3 è il valore complessivo
            int? newQuota = userDetails.data.service.quota + request.SpaceIncrement;
            StringContent content = new StringContent(JsonSerializer.ObjectToString(DocFly3Mapper.ToBaseUsersUpdateRequestDF3(userDetails.data.owner.userId, newQuota)), Encoding.UTF8, MediaType);

            using (var httpClient = MakeHttpClient())
            {
                addAuthToken(httpClient, content);
                using (HttpResponseMessage httpResponse = httpClient.PostAsync(apiUrl, content).Result)
                {
                    string json = httpResponse.Content.ReadAsStringAsync().Result;
                    response = JsonSerializer.StringToObject<DocFly3Response<BaseUserDetailsData>>(json);
                }
            }

            return response.ToSetQuotaResponseDF2();
        }

        /// <summary>
        /// La chiamata /updateStatoServizio di DocFly2 viene sostituita da una delle seguenti chiamate, in base allo stato di aggiornamento:
        /// - Sospensione servizio: /base/user/suspend
        /// - Riattivazione servizio: /base/user/resume
        /// - Disattivazione servizio: /base/user/deactivate
        /// </summary>
        /// <remarks>Docfly2 gestiva solamente gli stati <see cref="Business.DTO.Enums.ServiceStatus.Active"/>, <see cref="Business.DTO.Enums.ServiceStatus.Suspended"/> e <see cref="Business.DTO.Enums.ServiceStatus.Deleted"/>,
        /// che portavano rispettivamente all'attivazione, sospensione e cancellazione del servizio.</remarks>
        public DocFlyResponseResult<GenericResponse> SetStatus(StatusRequest request)
        {
            var userDetails = getUserDetails(request.Username);
            // In DF2 si utilizza lo username, in DF3 lo userId
            BaseUserStatusChangeRequest req = new BaseUserStatusChangeRequest()
            {
                userId = $"{userDetails.data.owner.userId}"
            };
            string urlAction;
            DocFly3ResponseArray<BaseUserStatusChangeData> response;

            switch (request.Status)
            {
                //attivazione
                case Business.DTO.Enums.ServiceStatus.ToBeActivated:
                case Business.DTO.Enums.ServiceStatus.Activating:
                case Business.DTO.Enums.ServiceStatus.Active:
                    urlAction = "resume";
                    break;

                //sospensione
                case Business.DTO.Enums.ServiceStatus.Suspending:
                case Business.DTO.Enums.ServiceStatus.Suspended:
                    urlAction = "suspend";
                    break;

                //disattivazione
                case Business.DTO.Enums.ServiceStatus.Deactivating:
                case Business.DTO.Enums.ServiceStatus.Deactivated:
                case Business.DTO.Enums.ServiceStatus.Deleted: // SWMP-6887: lo stato 'Deleted' equivale alla disattivazione
                    urlAction = "deactivate";
                    break;

                default:
                    throw new ArgumentException($"Status '{request.Status}' not managed");
            }
            string apiUrl = uriV3 + "/user/" + urlAction;
            StringContent content = new StringContent(JsonSerializer.ObjectToString(req), Encoding.UTF8, MediaType);

            using (HttpClient httpClient = MakeHttpClient())
            {
                addAuthToken(httpClient, content);
                using (HttpResponseMessage httpResponse = httpClient.PostAsync(apiUrl, content).Result)
                {
                    string json = httpResponse.Content.ReadAsStringAsync().Result;
                    response = JsonSerializer.StringToObject<DocFly3ResponseArray<BaseUserStatusChangeData>>(json);
                }
            }

            return response.ToGenericResponseDF2();
        }

        /// <summary>
        /// La chiamata /private/aggiornaAzienda di DocFly2 viene sostituita dalla chiamata /base/users/update in DocFly3
        /// </summary>
        public CreateUserResponse UpdateData(DocFlyAllineaAnagraficaRequest request)
        {
            string apiUrl = uriV3 + "/users/update";
            DocFly3Response<BaseUsersUpdateData> response;
            var userDetails = getUserDetails(request.username);
            StringContent content = new StringContent(JsonSerializer.ObjectToString(request.ToBaseUsersUpdateRequestDF3(userDetails.data.owner.userId)), Encoding.UTF8, MediaType);

            using (var httpClient = MakeHttpClient())
            {
                addAuthToken(httpClient, content);
                using (HttpResponseMessage httpResponse = httpClient.PostAsync(apiUrl, content).Result)
                {
                    string json = httpResponse.Content.ReadAsStringAsync().Result;
                    response = JsonSerializer.StringToObject<DocFly3Response<BaseUsersUpdateData>>(json);
                }
            }

            return response.ToUpdateDataResponseDF2();
        }

        public void Dispose()
        {
            //The signout method generates errors during provisioning operations. Under suggestion of docfly it should not be used.
            //SignOut();
        }

        #endregion

        #region Private

        #region Chiamata /private/creaAzienda di DocFly2

        /// <summary>
        /// Prima chiamata equivalente per /createUser di DocFly2
        /// </summary>
        private void BaseUserCreate(CreateUserRequest request)
        {
            string apiUrl = uriV3 + "/user/create";
            StringContent content = new StringContent(JsonSerializer.ObjectToString(request.ToBaseUserCreateDF3()), Encoding.UTF8, MediaType);

            using (HttpClient httpClient = MakeHttpClient())
            {
                addAuthToken(httpClient, content);
                using (HttpResponseMessage httpResponse = httpClient.PostAsync(apiUrl, content).Result)
                {
                    string json = httpResponse.Content.ReadAsStringAsync().Result;
                    DocFly3Response<BaseUserCreateData> response = JsonSerializer.StringToObject<DocFly3Response<BaseUserCreateData>>(json);
                    if (response == null && json != null)
                    {
                        throw new ApplicationException($"DocFly3: error decoding response, Raw text: '{json}'");
                    }
                    if (response.errors.IsNotEmpty())
                    {
                        // In caso di errore potrebbe essere una chiamata duplicata con lo stesso username, si verifica se esiste
                        // Con utente duplicato la chiamata restituisce erroneamente INVALIDUSERNAME, se non è mai presente è un errore di tipo diverso
                        if (!response.errors.Any(e => e.code == "INVALIDUSERNAME"))
                        {
                            throw new ApplicationException($"DocFly3: error(s) in /base/user/create call: {string.Join<Error>(",", response.errors)}");
                        }

                        // Potrebbe essere un utente duplicato, si richiedono i dettagli (la chiamata lancia già eccezione se l'utente non è stato trovato)
                        getUserDetails(request.username);
                    }
                }
            }
        }

        /// <summary>
        /// Seconda chiamata equivalente per /createUser di DocFly2
        /// </summary>
        private string BaseServiceContractData(CreateUserRequest request)
        {
            string apiUrl = uriV3 + "/service/contractdata";
            StringContent content = new StringContent(JsonSerializer.ObjectToString(request.ToBaseServiceContractDataDF3()), Encoding.UTF8, MediaType);

            using (HttpClient httpClient = MakeHttpClient())
            {
                addAuthToken(httpClient, content);
                using (HttpResponseMessage httpResponse = httpClient.PostAsync(apiUrl, content).Result)
                {
                    string json = httpResponse.Content.ReadAsStringAsync().Result;
                    DocFly3Response<BaseServiceContractdataData> response = JsonSerializer.StringToObject<DocFly3Response<BaseServiceContractdataData>>(json);
                    if (response == null && json != null)
                    {
                        throw new ApplicationException($"DocFly3: error decoding response, Raw text: '{json}'");
                    }
                    if (response.errors.IsEmpty())
                    {
                        // Nessun errore, si restituisce il serviceId ricevuto
                        return response.data.serviceId;
                    }

                    // In caso di chiamata duplicata si riceve erroneamente l'errore VALIDATIONERROR, in questo caso si riesce comunque a gestire il flusso
                    var validationError = response.errors.Where(e => e.code == "VALIDATIONERROR").FirstOrDefault();
                    if (validationError == null)
                    {
                        throw new ApplicationException($"DocFly3: error(s) in /base/service/contractdata call: {string.Join<Error>(",", response.errors)}");
                    }

                    // In caso di messaggio di errore duplicato l'ultimo valore di detailedMessage contiene il serviceId. Il messaggio è del tipo "Servizio di tipo BASE già attivo per l&#39;utente f17475d4-05c5-4c7e-863f-995a662bd842 con id 2e5db672-c241-4447-88ed-ba24cd898040"
                    // Questo è un GUID, quindi in caso di parsing positivo di questo valore si può utilizzare
                    Guid g;
                    if (!Guid.TryParse(validationError.detailedMessage.Split(' ').Last(), out g))
                    {
                        throw new ApplicationException($"DocFly3: error(s) in /base/service/contractdata call: {string.Join<Error>(",", response.errors)}");
                    }

                    return g.ToString();
                }
            }
        }

        /// <summary>
        /// Terza chiamata equivalente per /createUser di DocFly2
        /// </summary>
        private DocFly3Response<BaseServiceArchivesData> BaseServiceArchives(CreateUserRequest request, string serviceId)
        {
            string apiUrl = uriV3 + "/service/archives";
            StringContent content = new StringContent(JsonSerializer.ObjectToString(request.ToBaseServiceArchivesDF3(serviceId)), Encoding.UTF8, MediaType);
            using (HttpClient httpClient = MakeHttpClient())
            {
                addAuthToken(httpClient, content);
                using (HttpResponseMessage httpResponse = httpClient.PostAsync(apiUrl, content).Result)
                {
                    string json = httpResponse.Content.ReadAsStringAsync().Result;
                    // Ultima chiamata, errori gestiti nella conversione DF3 -> DF2 del chiamante
                    var response = JsonSerializer.StringToObject<DocFly3Response<BaseServiceArchivesData>>(json);

                    return response;
                }
            }
        }

        #endregion

        private LoginResponse SignIn()
        {
            string serviceUrl = service.uri + "uaa/login-custom";
            Dictionary<string, string> dict = new Dictionary<string, string>()
            {
                { "username", service.username },
                { "clientId", service.clientId },
                { "clientSecret", service.password },
                { "validity", service.timeoutInMilliseconds.ToString() }
            };
            StringContent content = new StringContent(JsonSerializer.ObjectToString<IEnumerable<KeyValuePair<string, string>>>(dict), Encoding.UTF8, MediaType);

            try
            {

                using (HttpClient httpClient = MakeHttpClient())
                {
                    using (HttpResponseMessage httpResponse = httpClient.PostAsync(serviceUrl, content).Result)
                    {
                        var success = httpResponse.IsSuccessStatusCode;
                        var json = httpResponse.Content.ReadAsStringAsync().Result;
                        var response = JsonSerializer.StringToObject<LoginResponse>(json);
                        var err = response == null ? JsonSerializer.StringToObject<DocFlyInternalErrorResponse>(json) : null;

                        if (err != null)
                        {
                            throw new InvalidOperationException($"Unable to sign into DocFly API service: Status '{err.status}', Error message '{err.message}', Error path '{err.path}'");
                        }

                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                if(ex.InnerException != null && ex.InnerException.GetType() == typeof(HttpRequestException)){
                    throw new Exception($"DocFly3 SignIn HttpRequestException: '{ex.InnerException.InnerException.Message}'", ex);
                }

                throw new Exception($"DocFly3 SignIn Error: ex: '{ex.Message}', InnerException: '{ex.InnerException?.Message}'", ex);
            }
        }

        private HttpClient MakeHttpClient()
        {
            return new HttpClient()
            {
                Timeout = TimeSpan.FromMilliseconds(service.timeoutInMilliseconds)
            };
        }

        private void addAuthToken(HttpClient httpClient, StringContent content)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authToken);
            content.Headers.Add("X-Channel", xChannel);
            content.Headers.Add("X-Origin", xChannel);
            content.Headers.Add("X-Provider", service.provider);
        }

        private Exception ExtractExceptionFromAggregate(AggregateException aex)
        {
            if (aex.InnerExceptions != null && aex.InnerExceptions.Count < 2)
            {
                var firstInnerEx = aex.InnerExceptions[0];
                var taskCanceledEx = firstInnerEx as TaskCanceledException;
                if (taskCanceledEx != null)
                {
                    return new TimeoutException(
                        "The request to DocFly service ({0}) timed out ({1}ms)".FormatEx(service.uri, service.timeoutInMilliseconds),
                        firstInnerEx);
                }
                return firstInnerEx;
            }
            return aex.Flatten();
        }

        private DocFly3Response<BaseUserDetailsData> getUserDetails(string username)
        {
            string apiUrl = uriV3 + "/user/details";
            DocFly3Response<BaseUserDetailsData> response;
            StringContent content = new StringContent(JsonSerializer.ObjectToString(new BaseUserDetailsRequest()
            {
                user = new DocFly3.Entities.User { username = username },
                //showExpiredServices = false
                showExpiredServices = true,
            }), Encoding.UTF8, MediaType);

            using (HttpClient httpClient = MakeHttpClient())
            {
                addAuthToken(httpClient, content);
                using (HttpResponseMessage httpResponse = httpClient.PostAsync(apiUrl, content).Result)
                {
                    string json = httpResponse.Content.ReadAsStringAsync().Result;
                    response = JsonSerializer.StringToObject<DocFly3Response<BaseUserDetailsData>>(json);
                    if (response == null && json != null)
                    {
                        throw new ApplicationException($"DocFly3: error decoding response, Raw text: '{json}'");
                    }
                    if (response.errors.IsNotEmpty())
                    {
                        throw new ApplicationException($"DocFly3: error(s) in /base/user/create call: {string.Join<Error>(",", response.errors)}");
                    }
                }
            }

            return response;
        }

        #endregion

    }
}
