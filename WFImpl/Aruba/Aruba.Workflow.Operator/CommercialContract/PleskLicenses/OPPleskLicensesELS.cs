using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using CC = Aruba.Workflow.Operator.CommercialContract;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.WebApi.Operator.Controllers.CommercialContract;
using Aruba.Business.ReadModel;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Configuration;

namespace Aruba.Workflow.Operator
{
    public class OPPleskLicensesELS : OperationBase<DTO.WFPleskLicensesELS_Request, CommercialContractNullWorkflowResult, NullWorkflowOperationValidator<DTO.WFPleskLicensesELS_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPPleskLicensesELS(DTO.WFPleskLicensesELS_Request parameter) : base(parameter)
        {
        }


        //private TECHNO_COMM_ReadModelInterface readModelInterface;
        //private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private TECHNO_PLESK_ReadModelInterface technoPleskModelInterface;
        public override void Run()
        {
            DTO.WFPleskLicensesELS_Request paramData = Parameter;
            //readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            //technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            technoPleskModelInterface = new TECHNO_PLESK_ReadModelInterface(UserContext);

            Result = new CommercialContractNullWorkflowResult();

            MessageCode processingResult;
            try

            {
                List<ReadModel.PleskLicenseELSInfo> dataToProcess = GetDataToProcess(paramData);
                if (dataToProcess.Count > 0)
                {
                    processingResult = ProcessData(dataToProcess);
                }
                else
                {
                    processingResult = null; //se non ci sono licenze da processare torniamo successo
                    //MessageCodesLicensePlesk.ERR_LICENSEPLESK_ELSLICENSESMISSING_EXCEPTION;
                }
            }
            catch (Exception ex)
            {
                processingResult = CC.ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_ELSLICENSERETRIEVAL_EXCEPTION, ex);
            }

            if (processingResult != null)
            {
                throw new WorkflowOperationException(processingResult);
            }

        }

        /* ATTENZIONE: la verifica del certificato SSL è stata disattivata
        # su richiesta esplicita del team di Management.
        # Questo codice è destinato esclusivamente a uso interno/test.
        # Disabilitare la verifica del certificato può esporre a gravi rischi di sicurezza (MITM).
        # Se usato in produzione, assicurarsi di comprendere e accettare le implicazioni.
        # Richiesta tracciata nel ticket: QA-58815
        # Data: 03/06/2025 - Autore: Matteo Lapetina*/

        private MessageCode ProcessData(List<ReadModel.PleskLicenseELSInfo> dataToProcess)
        {
            var db_licenses = technoPleskModelInterface.GetPleskLicenses();
            foreach (var data in dataToProcess)
            {
                var license = db_licenses.Where(x => !string.IsNullOrWhiteSpace(x.ChiaveLicenza) && x.ChiaveLicenza == data.KeyId.ToString()).FirstOrDefault();
                //if i already have the updated license with the correct status i dont need to do nothing, else i have to create the license
                if (license == null)
                {
                    //Get key detail and update database
                    var keyDetail = GetPleskKeyDetails(data.KeyId.ToString());
                    var licenseToUpdate = db_licenses.Where(x => x.CodiceLicenza.Contains(keyDetail.keyIdentifiers.keyNumber.Substring(0, keyDetail.keyIdentifiers.keyNumber.LastIndexOf('.')))).FirstOrDefault();
                    //For now, if we dont find a match, we do nothing, else we proceed with the update
                    if (licenseToUpdate != null)
                    {
                        //We Update the parent license with the correct ChiaveLicenza
                        var result = technoPleskModelInterface.UpdatePleskLicenseKey(licenseToUpdate.IdLicenza, data.KeyId.ToString());
                        //We create a new row in Lic_licenze with the new ELS Licenze, with the IDLicenza as ParentId
                        if (result)
                        {
                            technoPleskModelInterface.UpdateELSPleskLicense(licenseToUpdate.IdLicenza, keyDetail.expirationDate);
                        }
                    }          
                } 
            }
            //now we check for licenses to delete
            var elsKeys = dataToProcess.Select(data => data.KeyId.ToString()).ToHashSet();
            var licenseToClose = db_licenses.Where(lic => !elsKeys.Contains(lic.ChiaveLicenza) && !string.IsNullOrEmpty(lic.ChiaveLicenza)).ToList();
            foreach (var toClose in licenseToClose)
            {
                if (!technoPleskModelInterface.GetPleskLicenseStatus(toClose.IdLicenza).HasActiveTuxCareChildLicense)
                {
                    //We update the license, closing it
                    technoPleskModelInterface.USP_PleskLicenses_CloseELSPleskLicense(toClose.IdLicenza, DateTime.Now, DateTime.Now);
                }
               
            }
            return null;
        }

        private List<ReadModel.PleskLicenseELSInfo> GetDataToProcess(DTO.WFPleskLicensesELS_Request paramData)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            List<ReadModel.PleskLicenseELSInfo> dataToProcess = new List<ReadModel.PleskLicenseELSInfo>();
            string apiUrl = ConfigurationManager.AppSettings["PleskTuxcare.Domain.ApiELSKeyUrl"];
            string username = ConfigurationManager.AppSettings["PleskTuxcare.UserId"];
            string password = ConfigurationManager.AppSettings["PleskTuxcare.UserPassword"];

            string credentials = $"{username}:{password}";
            string base64Credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));

            var handler = new HttpClientHandler();
  
            handler.ServerCertificateCustomValidationCallback =
                (message, cert, chain, errors) => true; // Fidati sempre del certificato,  potenziale falla di sicurezza, ma è stato esplicitamente richiesto di riprodurre il comportamento nell'applicativo Attivazioni Plesk
            
            var httpClient = new HttpClient(handler);
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", base64Credentials);
            
            try
            {
               
                HttpResponseMessage response = httpClient.GetAsync(apiUrl).Result;

                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse =  response.Content.ReadAsStringAsync().Result;
                    dataToProcess = JsonConvert.DeserializeObject<List<ReadModel.PleskLicenseELSInfo>>(jsonResponse);
                    return dataToProcess;
                }
                else
                {
                    throw new Exception($"API Error: {response.StatusCode} - {response.ReasonPhrase}");
                }
            }
            catch (System.Threading.Tasks.TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                throw new Exception(ex.ToString() +" - Request Timeout after " + string.Format("{0:%h} hh {0:%m} mm {0:%s} ss", timer.Elapsed));
            }
            catch (System.Threading.Tasks.TaskCanceledException ex)
            {
                throw new Exception(ex.ToString() + " - Request Canceled  after " + string.Format("{0:%h} hh {0:%m} mm {0:%s} ss", timer.Elapsed));
            }
            catch (HttpRequestException ex)
            {
                throw new Exception(ex.ToString() + " - Request Had HTTP error");
            }
            catch (AggregateException ae)
            {
                var message = "";
                foreach (var ex in ae.InnerExceptions)
                {
                   
                    message +=($" {ex}");
                }
                throw new Exception(message);
            }
            //catch (Exception ex)
            //{
            //    throw new Exception(ex.ToString() + " - Request Had Generic error");
            //}
            finally
            {
                timer.Stop();
            }
        }


        private PleskLiceseELSDetails GetPleskKeyDetails(string key)
        {
            PleskLiceseELSDetails result = new PleskLiceseELSDetails();
            string apiUrl = ConfigurationManager.AppSettings["PleskTuxcare.Domain.ApiELSDetailUrl"] + key;
            string username = ConfigurationManager.AppSettings["PleskTuxcare.UserId"];
            string password = ConfigurationManager.AppSettings["PleskTuxcare.UserPassword"];

            // Encode credentials for Basic Auth
            string credentials = $"{username}:{password}";
            string base64Credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));

            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback =
                (message, cert, chain, errors) => true; // Fidati sempre del certificato, non è il massimo ma è stato riprodotto come fatto in Attivazioni

            var httpClient = new HttpClient(handler);
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", base64Credentials);

            try
            {
                HttpResponseMessage response = httpClient.GetAsync(apiUrl).Result;

                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = response.Content.ReadAsStringAsync().Result;
                    result = JsonConvert.DeserializeObject<PleskLiceseELSDetails> (jsonResponse);
                    return result;
                }
                else
                {
                    throw new Exception($"API Error: {response.StatusCode} - {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }

        }

        public override void Reverse()
        {
        }


    }
}



