using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly
{
    public enum MigrationStatus
    {
        [Description("Migrazione Utente non avviata")]
        USER_NOT_READY = 0,
        [Description("Migrazione Utente richiesta")]
        USER_READY = 1,
        [Description("Migrazione Utente in corso")]
        USER_PROCESSING = 2,
        [Description("Migrazione Utente completata")]
        USER_COMPLETED = 3,
        [Description("Migrazione Utente in errore")]
        USER_ERROR = 4,
        [Description("Attesa Bonifica")]
        USER_WAITING_FOR_SETTLEMENT = 5,
        [Description("Migrazione Documenti non avviata")]
        DOCS_NOT_READY = 10,
        [Description("Migrazione Documenti richiesta")]
        DOCS_READY = 11,
        [Description("Migrazione Documenti in corso")]
        DOCS_PROCESSING = 12,
        [Description("Migrazione Documenti completata")]
        DOCS_COMPLETED = 13,
        [Description("Migrazione Documenti in errore")]
        DOCS_ERROR = 14,
        [Description("Quadratura")]
        DOCS_QUADRATURA_COMPLETED = 15,
        [Description("Migrazione completata")]
        MIGRAZIONE_COMPLETATA = 20,
        [Description("Migrazione richiesta")]
        MIGRAZIONE_RICHIESTA = 25,
        [Description("Stato Migrazione sconosciuto")]
        UNKNOWN = 99,
        [Description("Sconosciuto al servizio di migrazione")]
        NOT_FOUND = -1
    }

    public class DocFlySession
        : IDocFlySession
    {
        private readonly DocFlyProvisioningService service;
        private readonly string authToken;
        private bool isSignedIn;

        public DocFlySession(DocFlyProvisioningService service)
        {
            //Gestione TLS
            ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

            this.service = service;
            var signInResponse = SignIn();

            if (signInResponse != null && signInResponse.data != null)
            {
                this.authToken = signInResponse.data.token;
            }
            this.isSignedIn = !string.IsNullOrWhiteSpace(this.authToken);

            if (!this.isSignedIn)
            {
                var errMsg = "Unable to sign into DocFly API service: {0}".FormatEx(signInResponse.message
                    ?? "No auth error information available.");
                throw new InvalidOperationException(errMsg);
            }

            Trace.WriteLine("Signed in to DocFly service.");
        }

        public string AuthToken { get { return authToken; } }

        public bool IsSignedIn { get { return isSignedIn; } }

        public CreateUserResponse CreateUser(CreateUserRequest request)
        {
            request.token = authToken;

            try
            {
                using (var httpClient = MakeHttpClient())
                {
                    Trace.WriteLine("Posting to DocFly \"private/creaAzienda\" endpoint...");
                    string createUserApiUri = "private/creaAzienda";

                    var formData = WebServiceUtils.ConvertToNameValueCollection(request, dateTimeFormat: "dd/MM/yyyy");
                    var formContent = new FormUrlEncodedContent(formData);
                    var httpResponse = httpClient.PostAsync(createUserApiUri, formContent).Result;
                    var json = "{}";

                    try
                    {
                        json = httpResponse.Content.ReadAsStringAsync().Result;
                        var response = JsonSerializer.StringToObject<CreateUserResponse>(json);
                        var err = response == null ? JsonSerializer.StringToObject<DocFlyInternalErrorResponse>(json) : null;

                        if (httpResponse.IsSuccessStatusCode && response != null && err == null)
                        {
                            response.Success = true;
                        }
                        else
                        {
                            if (err != null)
                            {
                                throw new InvalidOperationException("Unable to create a new DocFly user: {0} {1} {2}"
                                    .FormatEx(err.status, err.message, err.path));
                            }
                            else
                            {
                                throw new InvalidOperationException("Unable to create a new DocFly user: {0}"
                                    .FormatEx(json ?? "No Json response."));
                            }
                        }

                        Trace.WriteLine("Response received from \"private/creaAzienda\" endpoint.");
                        return response;
                    }
                    catch (Exception ex)
                    {
                        var err = JsonSerializer.StringToObject<DocFlyInternalErrorResponse>(json);

                        var response = new CreateUserResponse
                        {
                            Success = false,
                            ErrorMessage = "{0} - {1}".FormatEx(httpResponse.ReasonPhrase,
                                err != null
                                ? "".FormatEx("{0} {1} {2}", err.status, err.message ?? "Unknown error", err.path ?? service.uri.ToString())
                                : ex.Message),
                            ErrorCode = httpResponse.IsSuccessStatusCode ? null : (int?)httpResponse.StatusCode,
                        };
                        response.message = new Dictionary<string, string>() { { "error", response.ErrorMessage } };
                        return response;
                    }
                }
            }
            catch (AggregateException aex)
            {
                throw ExtractExceptionFromAggregate(aex);
            }
        }

        public CreateUserResponse UpdateData(Aruba.Business.DTO.ESecurity.DocFlyAllineaAnagraficaRequest request)
        {
            request.token = authToken;
            var json = "{}";
            try
            {
                using (var httpClient = MakeHttpClient())
                {
                    Trace.WriteLine("Posting to DocFly \"private/aggiornaAzienda\" endpoint...");
                    string createUserApiUri = "private/aggiornaAzienda";

                    var formData = WebServiceUtils.ConvertToNameValueCollection(request, dateTimeFormat: "dd/MM/yyyy");
                    var formContent = new FormUrlEncodedContent(formData);
                    var httpResponse = httpClient.PostAsync(createUserApiUri, formContent).Result;


                    try
                    {
                        json = httpResponse.Content.ReadAsStringAsync().Result;
                        var response = JsonSerializer.StringToObject<CreateUserResponse>(json);
                        var err = response == null ? JsonSerializer.StringToObject<DocFlyInternalErrorResponse2>(json) : null;

                        if (httpResponse.IsSuccessStatusCode && err == null)
                        {
                            response.Success = true;
                        }
                        else if (err != null)
                        {
                            throw new InvalidOperationException("Unable to update DocFly data user : {0} {1}".FormatEx(err.status, err.message));
                        }
                        else if (err == null)
                        {
                            response.Success = false;
                            response.ErrorMessage = "Unable to update DocFly data user " + json;
                            response.ErrorCode = httpResponse.IsSuccessStatusCode ? null : (int?)httpResponse.StatusCode;
                        }

                        Trace.WriteLine("Response received from \"private/aggiornaAzienda\" endpoint.");
                        return response;
                    }
                    catch (Exception)
                    {
                        //var err = JsonSerializer.StringToObject<DocFlyInternalErrorResponse2>(json);

                        return new CreateUserResponse
                        {
                            Success = false,
                            //ErrorMessage = "Unable to update DocFly data user {0} {1}".FormatEx(err.status, err.message),
                            ErrorMessage = "Unable to update DocFly data user " + json,
                            ErrorCode = httpResponse.IsSuccessStatusCode ? null : (int?)httpResponse.StatusCode,
                        };
                    }
                }
            }
            catch (AggregateException aex)
            {
                throw ExtractExceptionFromAggregate(aex);
            }

        }

        public Business.DTO.GetInfoAziendaResponse GetInfoAzienda(Aruba.Business.DTO.GetInfoAziendaRequest request)
        {
            request.token = authToken;

            try
            {
                using (var httpClient = MakeHttpClient())
                {
                    string createUserApiUri = "private/infoAzienda?token=" + request.token + "&username=" + request.username;

                    var formData = WebServiceUtils.ConvertToNameValueCollection(request, dateTimeFormat: "dd/MM/yyyy");
                    var formContent = new FormUrlEncodedContent(formData);
                    var httpResponse = httpClient.GetAsync(createUserApiUri).Result;
                    var json = "{}";

                    try
                    {
                        json = httpResponse.Content.ReadAsStringAsync().Result;
                        var response = JsonSerializer.StringToObject<Aruba.Business.DTO.GetInfoAziendaResponse>(json);
                        var err = response == null ? JsonSerializer.StringToObject<DocFlyInternalErrorResponse2>(json) : null;

                        if (httpResponse.IsSuccessStatusCode && err == null)
                        {
                            response.Success = true;
                        }
                        else
                        {
                            response.Success = false;
                            response.ErrorMessage = "Unable to get Info Azienda - " + json;
                            response.ErrorCode = httpResponse.IsSuccessStatusCode ? null : (int?)httpResponse.StatusCode;
                        }

                        Trace.WriteLine("Response received from \"private/infoAzienda\" endpoint.");
                        return response;
                    }
                    catch (Exception)
                    {
                        //var err = JsonSerializer.StringToObject<DocFlyInternalErrorResponse2>(json);

                        return new Aruba.Business.DTO.GetInfoAziendaResponse
                        {
                            Success = false,
                            ErrorMessage = "Unable to get Info Azienda - " + json,
                            ErrorCode = httpResponse.IsSuccessStatusCode ? null : (int?)httpResponse.StatusCode,
                        };
                    }
                }
            }
            catch (AggregateException aex)
            {
                throw ExtractExceptionFromAggregate(aex);
            }

        }

        public Business.DTO.DocFlyResponseResult<Business.DTO.QuotaResponse> GetQuota(Business.DTO.UsernameRequest request)
        {
            var response = new Business.DTO.DocFlyResponseResult<Business.DTO.QuotaResponse>();
            request.Token = authToken;

            try
            {
                using (var httpClient = MakeHttpClient())
                {
                    string getQuotaApiUri = String.Format("getQuotaProduttore?ticket={0}&username={1}", request.Token, request.Username);

                    var httpResponse = httpClient.GetAsync(getQuotaApiUri).Result;

                    var json = httpResponse.Content.ReadAsStringAsync().Result;
                    var result = JsonSerializer.StringToObject<ApiEntities.QuotaResponse>(json);

                    if (result != null)
                    {
                        response.Data = new Business.DTO.QuotaResponse()
                        {
                            Error = result.error,
                            ErrorType = result.errorType,
                            Result = result.result,
                            Timestamp = result.timestamp,
                            TotalUserSpace = result.totalUserSpace,
                            UsedUserSpace = result.usedUserSpace,
                            ArchiveList = new List<Business.DTO.ArchiveList>()
                        };

                        if (result.archiveList != null && result.archiveList.Any())
                        {
                            foreach (ApiEntities.ArchiveList archiveList in result.archiveList)
                            {
                                response.Data.ArchiveList.Add(new Business.DTO.ArchiveList()
                                {
                                    Name = archiveList.name,
                                    NodeRef = archiveList.nodeRef,
                                    Type = archiveList.type,
                                    UsedSpace = archiveList.usedSpace
                                });
                            }
                        }
                    }

                    if (httpResponse.IsSuccessStatusCode && response.Data != null)
                        response.Success = response.Data.Result.ToUpper() == "OK";
                    else
                        response.Success = false;

                    Trace.WriteLine("Response received from \"getQuotaProduttore\" endpoint.");
                }
            }
            catch (Exception ex)
            {
                if (ex is AggregateException)
                {
                    var tex = ExtractExceptionFromAggregate(ex as AggregateException);
                    if (tex is TimeoutException)
                        throw tex;
                }

                response = new Business.DTO.DocFlyResponseResult<Business.DTO.QuotaResponse>();
                response.ErrorMessage = string.Format("Unable to get Quota [{0}] - UserName: {1}", ex.Message, request.Username);
            }

            return response;
        }

        public Business.DTO.DocFlyResponseResult<Business.DTO.SetQuotaResponse> SetQuota(Business.DTO.SetQuotaRequest request)
        {
            var response = new Business.DTO.DocFlyResponseResult<Business.DTO.SetQuotaResponse>();
            request.Token = authToken;

            try
            {
                using (var httpClient = MakeHttpClient())
                {
                    string setQuotaApiUri = "updateQuotaProduttore";

                    var formData = WebServiceUtils.ConvertToNameValueCollection(new
                    {
                        ticket = request.Token,
                        username = request.Username,
                        spaceIncrement = request.SpaceIncrement
                    });

                    var formContent = new FormUrlEncodedContent(formData);

                    var httpResponse = httpClient.PostAsync(setQuotaApiUri, formContent).Result;

                    var json = httpResponse.Content.ReadAsStringAsync().Result;
                    var result = JsonSerializer.StringToObject<ApiEntities.SetQuotaResponse>(json);

                    if (result != null)
                    {
                        response.Data = new Business.DTO.SetQuotaResponse()
                        {
                            Timestamp = result.timestamp,
                            Result = result.result,
                            Error = result.error,
                            ErrorType = result.errorType,
                            UserSpace = result.userSpace
                        };
                    }

                    if (httpResponse.IsSuccessStatusCode && response.Data != null)
                        response.Success = response.Data.Result.ToUpper() == "OK";
                    else
                        response.Success = false;

                    Trace.WriteLine("Response received from \"updateQuotaProduttore\" endpoint.");
                }
            }
            catch (Exception ex)
            {
                if (ex is AggregateException)
                {
                    var tex = ExtractExceptionFromAggregate(ex as AggregateException);
                    if (tex is TimeoutException)
                        throw tex;
                }

                response = new Business.DTO.DocFlyResponseResult<Business.DTO.SetQuotaResponse>();
                response.ErrorMessage = string.Format("Unable to set quota [{0}] - UserName: {1}", ex.Message, request.Username);
            }

            return response;
        }

        public Business.DTO.DocFlyResponseResult<Business.DTO.GenericResponse> SetStatus(Business.DTO.StatusRequest request)
        {
            var response = new Business.DTO.DocFlyResponseResult<Business.DTO.GenericResponse>();
            request.Token = authToken;

            try
            {
                string newStatus;
                switch (request.Status)
                {
                    case ServiceStatus.Active:
                        newStatus = "ATTIVO";
                        break;
                    case ServiceStatus.Deleted:
                        newStatus = "NON_ATTIVO";
                        break;
                    case ServiceStatus.Suspended:
                        newStatus = "SOSPESO";
                        break;
                    default:
                        throw new Exception("Status not managed.");
                }

                using (var httpClient = MakeHttpClient())
                {
                    string setServiceStatusApiUri = "updateStatoServizio";

                    var formData = WebServiceUtils.ConvertToNameValueCollection(new
                    {
                        ticket = request.Token,
                        username = request.Username,
                        status = newStatus
                    });

                    var formContent = new FormUrlEncodedContent(formData);

                    var httpResponse = httpClient.PostAsync(setServiceStatusApiUri, formContent).Result;

                    var json = httpResponse.Content.ReadAsStringAsync().Result;
                    var result = JsonSerializer.StringToObject<ApiEntities.GenericResponse>(json);

                    if (result != null)
                    {
                        response.Data = new Business.DTO.GenericResponse()
                        {
                            Timestamp = result.timestamp,
                            Result = result.result,
                            Error = result.error,
                            ErrorType = result.errorType
                        };
                    }

                    if (httpResponse.IsSuccessStatusCode && response.Data != null)
                        response.Success = response.Data.Result.ToUpper() == "OK";
                    else
                        response.Success = false;

                    Trace.WriteLine("Response received from \"updateStatoServizio\" endpoint.");
                }
            }
            catch (Exception ex)
            {
                if (ex is AggregateException)
                {
                    var tex = ExtractExceptionFromAggregate(ex as AggregateException);
                    if (tex is TimeoutException)
                        throw tex;
                }

                response = new Business.DTO.DocFlyResponseResult<Business.DTO.GenericResponse>();
                response.ErrorMessage = string.Format("Unable to set status [{0}] - UserName: {1}", ex.Message, request.Username);
            }

            return response;
        }

        public Business.DTO.DocFlyResponseResult<Business.DTO.GenericResponse> SetExpirationDate(Business.DTO.ExpirationDateRequest request)
        {
            var response = new Business.DTO.DocFlyResponseResult<Business.DTO.GenericResponse>();
            request.Token = authToken;

            try
            {
                using (var httpClient = MakeHttpClient())
                {
                    string setServiceExpirationDateApiUri = "updateDataServizio";

                    var formData = WebServiceUtils.ConvertToNameValueCollection(new
                    {
                        ticket = request.Token,
                        username = request.Username,
                        expireDate = request.ExpirationDateUtc.Date.ToString("yyyy-MM-dd")
                    });

                    var formContent = new FormUrlEncodedContent(formData);

                    var httpResponse = httpClient.PostAsync(setServiceExpirationDateApiUri, formContent).Result;

                    var json = httpResponse.Content.ReadAsStringAsync().Result;
                    var result = JsonSerializer.StringToObject<ApiEntities.GenericResponse>(json);

                    if (result != null)
                    {
                        response.Data = new Business.DTO.GenericResponse()
                        {
                            Timestamp = result.timestamp,
                            Result = result.result,
                            Error = result.error,
                            ErrorType = result.errorType
                        };
                    }

                    if (httpResponse.IsSuccessStatusCode && response.Data != null)
                    {
                        if (response.Data.Result.ToUpper() == "OK")
                        {
                            response.Success = true;
                        }
                        else
                        {
                            response.Success = false;
                            response.ErrorMessage = response.Data.Error;
                        }
                    }
                    else
                        response.Success = false;

                    Trace.WriteLine("Response received from \"updateDataServizio\" endpoint.");
                }
            }
            catch (Exception ex)
            {
                if (ex is AggregateException)
                {
                    var tex = ExtractExceptionFromAggregate(ex as AggregateException);
                    if (tex is TimeoutException)
                        throw tex;
                }

                response = new Business.DTO.DocFlyResponseResult<Business.DTO.GenericResponse>();
                response.ErrorMessage = string.Format("Unable to set expiration date [{0}] - UserName: {1}", ex.Message, request.Username);
            }

            return response;
        }

        public Business.DTO.DocFlyResponseResult<Business.DTO.MigrationStatusResponse> GetMigrationStatus(Business.DTO.UsernameRequest request)
        {
            var response = new Business.DTO.DocFlyResponseResult<Business.DTO.MigrationStatusResponse>();
            request.Token = authToken;

            try
            {
                using (var httpClient = MakeHttpClient())
                {
                    string getQuotaApiUri = string.Format("df3MigrationStatus?ticket={0}&username={1}", request.Token, request.Username);
                    
                    var httpResponse = httpClient.GetAsync(getQuotaApiUri).Result;
                    
                    var json = httpResponse.Content.ReadAsStringAsync().Result;
                    var result = JsonSerializer.StringToObject<ApiEntities.MigrationStatusResponse>(json);
                                        
                    if (result != null)
                    {
                        MigrationStatus migrationStatus;

                        // DF3: Gestione utente non trovato sul WS di migrazione DF2
                        if (result.message?.Equals("USER_NOT_FOUND", StringComparison.OrdinalIgnoreCase) == true)
                        {
                            migrationStatus = MigrationStatus.NOT_FOUND;
                        } else
                        {
                            if (!Enum.TryParse(result.data.result, true, out migrationStatus))
                                migrationStatus = MigrationStatus.UNKNOWN;
                        }

                        response.Data = new Business.DTO.MigrationStatusResponse()
                        {
                            Error = result.error,
                            ErrorType = result.errorType,
                            Result = result.data?.result,
                            Timestamp = result.data?.timestamp,
                            Status = (int)migrationStatus,
                        };
                    }
                    response.Success = response.Data != null;

                    Trace.WriteLine("Response received from \"df3MigrationStatus\" endpoint.");
                }
            }
            catch (Exception ex)
            {
                if (ex is AggregateException)
                {
                    var tex = ExtractExceptionFromAggregate(ex as AggregateException);
                    if (tex is TimeoutException)
                        throw tex;
                }

                response = new Business.DTO.DocFlyResponseResult<Business.DTO.MigrationStatusResponse>();
                response.ErrorMessage = string.Format("Unable to get migration status [{0}] - UserName: {1}", ex.Message, request.Username);
            }

            return response;
        }

        private LogInResponse SignIn()
        {
            Trace.WriteLine("Signing in to DocFly service...");

            try
            {
                using (var httpClient = MakeHttpClient())
                {
                    IEnumerable<KeyValuePair<string, string>> formData;

                    if (String.IsNullOrEmpty(service.userToImpersonate))
                    {
                        formData = WebServiceUtils.ConvertToNameValueCollection(new
                        {
                            username = service.username,
                            password = service.password
                        });
                    }
                    else
                    {
                        formData = WebServiceUtils.ConvertToNameValueCollection(new
                        {
                            username = service.username,
                            password = service.password,
                            extrainfo = service.userToImpersonate
                        });
                    }

                    var formContent = new FormUrlEncodedContent(formData);
                    var httpResponse = httpClient.PostAsync("signin", formContent).Result;
                    var json = httpResponse.Content.ReadAsStringAsync().Result;

                    var response = JsonSerializer.StringToObject<LogInResponse>(json);
                    var err = response == null ? JsonSerializer.StringToObject<DocFlyInternalErrorResponse>(json) : null;

                    if (err != null)
                    {
                        throw new InvalidOperationException("Unable to sign into DocFly API service: {0} {1} {2}"
                            .FormatEx(err.status, err.message, err.path));
                    }

                    return response ?? new LogInResponse
                    {
                        message = "No reply from DocFly API service.",
                        data = new UserData { }
                    };
                }
            }
            catch (AggregateException aex)
            {
                throw ExtractExceptionFromAggregate(aex);
            }
        }

        private void SignOut()
        {
            if (!isSignedIn) return;

            try
            {
                using (var httpClient = MakeHttpClient())
                {
                    var httpResponse = httpClient.DeleteAsync("signout?ticket=" + authToken).Result;
                    if (!httpResponse.IsSuccessStatusCode)
                    {
                        var json = httpResponse.Content.ReadAsStringAsync().Result;
                        var err = JsonSerializer.StringToObject<DocFlyInternalErrorResponse>(json);
                        if (err != null)
                        {
                            throw new InvalidOperationException("Unable to sign out of DocFly API service: {0} {1} {2}"
                                .FormatEx(err.status, err.message, err.path)); throw new InvalidOperationException();
                        }
                    }

                    isSignedIn = !httpResponse.IsSuccessStatusCode;
                }
            }
            catch (AggregateException aex)
            {
                throw ExtractExceptionFromAggregate(aex);
            }

            if (isSignedIn)
            {
                throw new InvalidOperationException("Unable to sign out of DocFly API service.");
            }

            Trace.WriteLine("Signed out from DocFly service.");
        }

        private HttpClient MakeHttpClient()
        {
            return new HttpClient() { BaseAddress = new Uri(service.uri), Timeout = TimeSpan.FromMilliseconds(service.timeoutInMilliseconds) };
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

        private string MakeErrorMessage(string msg, IDictionary<string, string> validationMessages)
        {
            validationMessages = validationMessages ?? new Dictionary<string, string>
                {
                    { "error", "No error information available" }
                };

            return validationMessages.Aggregate(new StringBuilder(msg).AppendLine(), (sb, kvp) =>
            {
                sb.AppendFormat("\t\"{0}\" {1}\n", kvp.Key, kvp.Value);
                return sb;
            }).ToString();
        }

        void IDisposable.Dispose()
        {
            //The signout method generates errors during provisioning operations. Under suggestion of docfly it should not be used.
            //SignOut();
        }
    }
}
