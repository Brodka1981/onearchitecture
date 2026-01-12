
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using System.Configuration;
using System.IO;
using System.Xml;
using System.Reflection;
using System.Globalization;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class EXTerminateKeyPleskLicense
    {
        public DTO.ProcessiLicenzePleskData Parameter { get; private set; }
        public ReadModel.WFExecProcessPleskLicense_DataProcessed Result { get; set; }
        public UserContext UserContext { get; set; }
        public EXTerminateKeyPleskLicense(DTO.ProcessiLicenzePleskData processiLicenzePleskData, UserContext userContext)
        {
            Parameter = processiLicenzePleskData;
            UserContext = userContext;
        }
        private TECHNO_PLESK_ModelInterface technoPleskModelInterface;
        private TECHNO_PLESK_ReadModelInterface technoPleskReadModelInterface;
        
        public void Run()
        {
            technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);
            technoPleskReadModelInterface = new TECHNO_PLESK_ReadModelInterface(UserContext);
            int phaseNumber = Parameter.NumeroFase.GetValueOrDefault(0);
            
            var resultStep = initResult(phaseNumber);
            //qui va il codice
            try { 
            int tentativiEseguiti = Parameter.NumeroTentativiEseguiti.GetValueOrDefault(0);
            if (Parameter.NumeroFase.HasValue && Parameter.NumeroTentativi <= tentativiEseguiti && !Parameter.Evaso.GetValueOrDefault(false))
            {
                // ho superato il numero massimo di tentativi posso solo chiudere la fase e il processo 
                resultStep = setResult(Parameter.NumeroFase.Value, false,PleskProcessStatus.Errore.ToString(), 0, MessageCodesLicensePlesk.ERR_LICENSEPLESK_EXECMETHOD_STEP_MAXATTEMPTSEXCEEDED.Message);
                technoPleskModelInterface.UpdateProcessoLicenzePlesk(Parameter.IDPleskLicense, (int)PleskProcessStatus.Errore, 0);

            }
            else
            {
                resultStep = manageStep(Parameter, phaseNumber);
            }

            Result = resultStep;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_PROCESS_TERMINATE_FAILED, e))
                {
                    SystemException = e
                };
            }
        }

        private ReadModel.WFExecProcessPleskLicense_DataProcessed initResult(int phaseNumber)
        {
            var result = new ReadModel.WFExecProcessPleskLicense_DataProcessed()
            {
                IDPleskLicense = Parameter.IDPleskLicense,
                MethodName = Parameter.Metodo,
                StatoProcesso=Parameter.StatoProcesso,
                PhaseNumber = phaseNumber,
                Success = false,
                ErrorCode = null,
                ErrorDescription = null
            };
            return result;
        }
        private ReadModel.WFExecProcessPleskLicense_DataProcessed setResult(int phaseNumber, bool isStepOk, string statoProcesso, int? errorCode, string errorDescription)
        {
            var result = new ReadModel.WFExecProcessPleskLicense_DataProcessed()
            {
                IDPleskLicense = Parameter.IDPleskLicense,
                MethodName = Parameter.Metodo,
                StatoProcesso=statoProcesso,
                PhaseNumber = phaseNumber,
                Success = isStepOk,
                ErrorCode = isStepOk ? null : errorCode,
                ErrorDescription = isStepOk ? null : errorDescription
            };
            return result;
        }
        private ReadModel.WFExecProcessPleskLicense_DataProcessed manageStep(DTO.ProcessiLicenzePleskData processiLicenzePleskData, int phaseNumber)
        {

            var resultStep = initResult(phaseNumber);
            string modelBrokerRequest = string.Empty;
            bool isPhaseInit = false;
            try
            {
                //ho una fase in corso - riprendo da quella
                if (phaseNumber <= 0) // il processo non è iniziato 
                {
                    phaseNumber = 1;
                    modelBrokerRequest = processiLicenzePleskData.ProcessBrokerRequest;
                    resultStep = InitStep(processiLicenzePleskData, phaseNumber);
                    if (resultStep.Success)
                    {
                        isPhaseInit = true;
                    }
                }
                else
                {
                    isPhaseInit = true;
                }
                if (isPhaseInit)
                {
                    switch ((PleskPhases)phaseNumber)
                    {
                        case PleskPhases.PhaseOne:
                            //fase 1 non completa riprendo da qui
                            resultStep = PrimaFase(processiLicenzePleskData, phaseNumber);
                            if (resultStep.Success)
                            {
                                phaseNumber = 2;
                                resultStep = InitStep(processiLicenzePleskData, phaseNumber);
                                if (resultStep.Success)
                                {
                                    resultStep = SecondaFase(processiLicenzePleskData, phaseNumber);
                                    //finalizza processo
                                }

                            }
                            break;
                        case PleskPhases.PhaseTwo:
                            //fase 2 non completa riprendo da qui
                            resultStep = SecondaFase(processiLicenzePleskData, phaseNumber);
                            //finalizza processo
                            break;

                    }
                }
                
            }
            catch (Exception ex)
            {
                resultStep = setResult(phaseNumber, false, processiLicenzePleskData.StatoProcesso,ex.HResult, ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_EXECMETHOD_STEP_NOTINITIALIZED, ex).Message);
            }

            return resultStep;
        }

        private ReadModel.WFExecProcessPleskLicense_DataProcessed InitStep(DTO.ProcessiLicenzePleskData paramData, int phaseNumber)
        {  
            var resultStep = initResult(phaseNumber);
            ReadModel.LicensePhase detailPhase = new ReadModel.LicensePhase();
            DTO.TransationResult tr = new DTO.TransationResult();
            string modelBrokerRequest = string.Empty;
            try {
                detailPhase = technoPleskReadModelInterface.GetLicensePhase(paramData.IDPleskLicense, phaseNumber);

                if (detailPhase == null)
                {
                    DTO.PleskPhaseProces pleskPhaseProces = new DTO.PleskPhaseProces()
                    {
                        IDPleskLicense = paramData.IDPleskLicense,
                        NumeroFase = phaseNumber,
                        ModelBrokerRequest = modelBrokerRequest
                    };

                    tr=technoPleskModelInterface.AddPleskPhase(pleskPhaseProces);
                    if (tr.ReturnValue > 0)
                    {
                        resultStep.Success = true;
                    }
                    else
                    {
                        resultStep = setResult(phaseNumber, false, paramData.StatoProcesso, tr.ReturnValue, tr.DescErrore);
                    }
                }
                else
                {
                    resultStep.Success = true;
                }
            }
            catch (Exception ex)
            {
                resultStep = setResult(phaseNumber, false, paramData.StatoProcesso, ex.HResult, ex.Message);
                SetAttemptsStepsLicense(paramData, phaseNumber, ex.Message);
            }

            return resultStep;

        }
        private ReadModel.WFExecProcessPleskLicense_DataProcessed PrimaFase(DTO.ProcessiLicenzePleskData paramData, int phaseNumber)
        {
            var resultStep = initResult(phaseNumber);
            
            string kaLogin = ConfigurationManager.AppSettings["KALOGIN"];
            string AccountType = ConfigurationManager.AppSettings["PLESK_ACCOUNT_FLAT"];
            DTO.TerminatePleskLicensePhaseTwo terminatePleskLicensePhaseTwo = new DTO.TerminatePleskLicensePhaseTwo();
            string modelBrokerRequest = null;
            
            try
            {
                var detailPhase = technoPleskReadModelInterface.GetLicensePhase(paramData.IDPleskLicense, phaseNumber);

                if (detailPhase != null)
                {
                    var requestTerminateKey = JsonSerializer.StringToObject<DTO.RequestTerminateKey>(paramData.ProcessBrokerRequest);

                    /*fase 1 termina licenza*/
                    // leggo i dettagli della licenza per verificare se è Purchased o MonthlyLease
                    ReadModel.PleskLicenseDetails infoLicenze = technoPleskReadModelInterface.GetInfoPleskLicense(requestTerminateKey.LicenseCode, 0);
                    if (infoLicenze != null && !infoLicenze.IsLease)
                    {
                        /* faccio solo la revoca in fase 2 */


                        ReadModel.TerminateLicensePleskResult revocaResult = new ReadModel.TerminateLicensePleskResult()
                        {
                            ResultCode = 0,
                            ResultDesc = string.Empty,
                            KeyNumber = infoLicenze.CodiceLicenza
                        };
                      
                        terminatePleskLicensePhaseTwo = new DTO.TerminatePleskLicensePhaseTwo()
                        {
                            RequestTerminateKey = requestTerminateKey,
                            TerminateLicensePleskResult = revocaResult
                        };

                        modelBrokerRequest = JsonSerializer.ObjectToString<DTO.TerminatePleskLicensePhaseTwo>(terminatePleskLicensePhaseTwo);
                        resultStep = ConsolidaStep(paramData, phaseNumber, modelBrokerRequest, true, detailPhase.NumberAttempts + 1, string.Empty);
                      
                    } //  (infoLicenze != null && !infoLicenze.IsLease)

                    else
                    {
                        Attivazioni.AttivazioniSoapClient client = new Attivazioni.AttivazioniSoapClient("AttivazioniSoap12");
                        client.InnerChannel.OperationTimeout = TimeSpan.FromSeconds(80);
                        var retXml = new Attivazioni.returnValues();
                        string licenseCode = setKeyNumber(requestTerminateKey.LicenseCode);
                        retXml = client.terminateKey(licenseCode);
                        if (retXml.ErrorNumber == "0")
                        {
                            ReadModel.TerminateLicensePleskResult licensePleskResult = DeserializePleskLicenseResult(retXml.returnValue);
                            if (licensePleskResult.ResultCode == 100 || licensePleskResult.ResultCode == 110)
                            {

                                 terminatePleskLicensePhaseTwo = new DTO.TerminatePleskLicensePhaseTwo()
                                {
                                    RequestTerminateKey = requestTerminateKey,
                                    TerminateLicensePleskResult = licensePleskResult
                                };

                                modelBrokerRequest = JsonSerializer.ObjectToString<DTO.TerminatePleskLicensePhaseTwo>(terminatePleskLicensePhaseTwo);

                                resultStep = ConsolidaStep(paramData, phaseNumber, modelBrokerRequest, true, detailPhase.NumberAttempts + 1, string.Empty);


                            }
                            //gestire i messaggi di ritorno
                            else
                            {
                                resultStep = setResult(phaseNumber, false, paramData.StatoProcesso, licensePleskResult.ResultCode, licensePleskResult.ResultDesc);
                                SetAttemptsStepsLicense(paramData, phaseNumber, licensePleskResult.ResultDesc);
                            }
                        }
                        else
                        {
                            resultStep = setResult(phaseNumber, false, paramData.StatoProcesso, Convert.ToInt32(retXml.ErrorNumber), retXml.ErrorDescription);
                            SetAttemptsStepsLicense(paramData, phaseNumber, retXml.ErrorDescription);
                        }
                    } //  (infoLicenze != null && !infoLicenze.IsLease)
                }
            }
            catch (Exception ex)
            {
                resultStep = setResult(phaseNumber, false, paramData.StatoProcesso, ex.HResult, ex.Message);
                SetAttemptsStepsLicense(paramData, phaseNumber, ex.Message);
            }

            return resultStep;
        }
        private ReadModel.WFExecProcessPleskLicense_DataProcessed SecondaFase(DTO.ProcessiLicenzePleskData paramData, int phaseNumber)
        {
         
            var returnStep = initResult(phaseNumber);
            int idPleskLicense = paramData.IDPleskLicense;
            int idLicenza = 0;
            string codiceLicenza = string.Empty;
            string modelBrokerRequest = string.Empty;
            int previousPhase = phaseNumber - 1;

            bool isActionOK = false;
            string descrTermina = string.Empty;
            string EsitoTermina = string.Empty;
            int errNumber = 0;
            string errDescription = string.Empty;
            string stepMessage = string.Empty;
            string statoProcesso = paramData.StatoProcesso;
            technoPleskModelInterface.BeginTransaction();
          
            try
            {
                ReadModel.LicensePhase detailPreviousPhase = technoPleskReadModelInterface.GetLicensePhase(idPleskLicense, previousPhase);


                if (detailPreviousPhase != null && detailPreviousPhase.Done)
                {
                    ReadModel.LicensePhase detailPhase = technoPleskReadModelInterface.GetLicensePhase(idPleskLicense, phaseNumber);

                    DTO.TerminatePleskLicensePhaseTwo terminatePleskLicensePhaseTwo = JsonSerializer.StringToObject<DTO.TerminatePleskLicensePhaseTwo>(detailPreviousPhase.ModelBrokerRequest);
                    codiceLicenza = terminatePleskLicensePhaseTwo.RequestTerminateKey.LicenseCode;

                    // leggo l'idLicenza 
                    ReadModel.PleskLicenseDetails infoLicenze = technoPleskReadModelInterface.GetInfoPleskLicense(codiceLicenza, idLicenza);
                    if (infoLicenze != null)
                    {
                        DTO.TransationResult tResult = new DTO.TransationResult();

                        idLicenza = infoLicenze.IDLicenza;
                        string azioneLicenza= "terminata";
                        string descrOperazione = string.Empty;
                        bool isActionDone = false;
                        string descrAction = string.Empty;
                        if (!infoLicenze.IsLease)
                        {
                            /* faccio la revoca */
                            azioneLicenza = "revocata";
                            descrOperazione = "REVOCA LICENZA MANUALE";
                            tResult = technoPleskModelInterface.RevocaLicenza(infoLicenze.IDLicenza, terminatePleskLicensePhaseTwo.RequestTerminateKey.OperatorTermination, infoLicenze.NomeTabServizio, infoLicenze.ServiceID);
                        }
                        else {
                            azioneLicenza = "terminata";
                            descrOperazione = String.Format("CESSAZIONE LICENZA COMPOSIZIONE: {0}", idLicenza);
                            tResult = technoPleskModelInterface.AggiornaDataCessazioneLicenza(iDLicenza: idLicenza);
                        }



                        if (tResult.ReturnValue <= 0)
                        {
                            errNumber = tResult.ReturnValue;
                            errDescription = tResult.DescErrore;
                            descrTermina = String.Format("{0} con errore",azioneLicenza);
                            descrAction = string.Format("{0}: {1} - {2}", descrTermina, errNumber.ToString(), errDescription);
                            EsitoTermina = "KO";
                        }
                        else
                        {
                            isActionDone = true;
                            isActionOK = true;
                            descrTermina = String.Format("{0} correttamente", azioneLicenza);
                            descrAction = descrTermina;
                            EsitoTermina = "OK";
                        }

                        tResult = technoPleskModelInterface.InserisciStoricoOperazioniLicenza(idLicenza,descrOperazione,
                                                                                   terminatePleskLicensePhaseTwo.RequestTerminateKey.OperatorTermination,
                                                                                   EsitoTermina, descrTermina);

                        if (tResult.ReturnValue <= 0)
                        {
                            isActionOK = isActionDone ? true :false;
                            errNumber = tResult.ReturnValue;
                            errDescription = tResult.DescErrore;
                            descrTermina = "errore storicizzazione";
                            EsitoTermina = "KO";
                            stepMessage = isActionDone? String.Format("{0}: {1}", descrTermina,errDescription): String.Format("{0} - {1}: {2}", descrAction,descrTermina, errDescription);

                        }
                        else
                        {
                            isActionOK = isActionDone ? true : false; 
                            descrTermina = string.Empty;
                            EsitoTermina = "OK";
                            stepMessage = isActionDone ? string.Empty : descrAction;
                        }

                    }
                    else
                    {
                        isActionOK = true;
                        descrTermina = string.Empty;
                        EsitoTermina = "OK";
                        stepMessage = string.Empty;

                    }


                   
                    returnStep = ConsolidaStep(paramData, phaseNumber, modelBrokerRequest, isActionOK, detailPhase.NumberAttempts + 1, stepMessage);

                    if (returnStep.Success && isActionOK)
                    {
                        statoProcesso = PleskProcessStatus.Chiuso.ToString();
                        technoPleskModelInterface.UpdateProcessoLicenzePlesk(idPleskLicense, (int)PleskProcessStatus.Chiuso, idLicenza);
                    }
                }
                if (returnStep.Success)
                {
                    technoPleskModelInterface.CommitTransaction();
                }
                else
                {
                    technoPleskModelInterface.RollbackTransaction();
                }

                returnStep = setResult(phaseNumber, isActionOK, statoProcesso, errNumber, stepMessage);
            }
            catch (Exception ex)
            {
                technoPleskModelInterface.RollbackTransaction();
                returnStep = setResult(phaseNumber, false, statoProcesso, ex.HResult, ex.Message);

                SetAttemptsStepsLicense(paramData, phaseNumber, ex.Message);
            }

            return returnStep;

        }
        private ReadModel.TerminateLicensePleskResult DeserializePleskLicenseResult(string xmlReturnValue)
        {
            ReadModel.TerminateLicensePleskResult licensePleskResult = new ReadModel.TerminateLicensePleskResult();
            string propertyActive = string.Empty;


            StringReader sr = new StringReader(xmlReturnValue);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(sr);

            XmlElement root = xmlDoc.DocumentElement;

            var objXml = xmlDoc.SelectNodes("//params/param/value/struct/member");

            Type objlp = licensePleskResult.GetType();
            PropertyInfo[] properties = objlp.GetProperties();
            Dictionary<string, string> dataXmlInsert = new Dictionary<string, string>();


            foreach (XmlNode item in objXml)
            {
                foreach (XmlNode it in item.ChildNodes)
                {
                    if (it.Name.ToLower() == "name")
                    {
                        foreach (PropertyInfo pi in properties)
                        {
                            if ((it.InnerText.ToLower() == pi.Name.ToLower()))
                            {
                                if (!dataXmlInsert.ContainsKey(pi.Name))
                                {
                                    dataXmlInsert.Add(pi.Name, "");
                                    propertyActive = pi.Name;
                                }
                            }
                        }
                    }
                    else if (it.Name.ToLower() == "value")
                    {
                        int outResult = 0;

                        if (propertyActive == "ResultCode")
                        {
                            if (int.TryParse(it.InnerText, out outResult))
                            {
                                dataXmlInsert[propertyActive] = it.InnerText;
                                propertyActive = "";
                            }

                        }
                        else
                        {
                            dataXmlInsert[propertyActive] = it.InnerText;
                            propertyActive = "";
                        }

                    }
                }
            }

            foreach (var item in dataXmlInsert)
            {
                var prop = properties.FirstOrDefault(a => a.Name == item.Key);

                 int outResult = 0;
               
                    if (int.TryParse(item.Value, out outResult))
                    {
                        prop.SetValue(licensePleskResult, outResult);
                    }
                    else
                    {
                        prop.SetValue(licensePleskResult, item.Value);
                    }
               
            }

            return licensePleskResult;
        }
        private ReadModel.WFExecProcessPleskLicense_DataProcessed ConsolidaStep(DTO.ProcessiLicenzePleskData paramData, int phaseNumber, string modelBrokerRequest, bool isDone, int numeroTentativi, string stepMessage)
        {
          //  var technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);
            var resultStep = initResult(phaseNumber);
            try
            {
                technoPleskModelInterface.UpdatePhasePleskLicense(paramData.IDPleskLicense, phaseNumber, modelBrokerRequest, isDone == true ? 1 : 0, numeroTentativi, stepMessage);
                resultStep.Success = true;
            }
            catch (Exception ex)
            {
                resultStep = setResult(phaseNumber, false, paramData.StatoProcesso,ex.HResult, ex.Message);
            }

            return resultStep;
        }

        private ReadModel.WFExecProcessPleskLicense_DataProcessed SetAttemptsStepsLicense(DTO.ProcessiLicenzePleskData paramData, int phaseNumber, string stepMessage)
        {
          //  var technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);
            var resultStep = initResult(phaseNumber);
            try
            {
                technoPleskModelInterface.SetAttemptsStepsLicense(paramData.IDPleskLicense, phaseNumber, stepMessage);
                resultStep.Success = true;
            }
            catch (Exception ex)
            {
                resultStep = setResult(phaseNumber, false,paramData.StatoProcesso, ex.HResult, ex.Message);
            }

            return resultStep;
        }
        private string setKeyNumber(string keyNumber)
        {
            char separator = '.';
            string result = keyNumber;
            var arrKeyNumber = keyNumber.Split(separator);
            if (arrKeyNumber.Length > 2)
                result = string.Join(separator.ToString(), arrKeyNumber, 0, arrKeyNumber.Length - 1);

            return result;
        }
         // funzione check licenze a pagamento, restituisce 1 se la chiave è a pagamento
        private bool CheckLicenzaPagamento(int IdTipoLicenza) {

            bool licenzaPagamento = false;

            ReadModel.TypePleskLicenseDetail typeLicense = technoPleskReadModelInterface.GetTypePleskLicenseDetail(IdTipoLicenza);
            //strSql = "Select IDTipoLicenza From STD_TipiLicenze where DescrizioneLicenza like '%<AC2>%' and IDTipoLicenza = " & IdTipoLicenzaChk
            //Set rsLicenze = conn.execute(strSql)
            //if not rsLicenze.EOF then CheckLicenzaPagamento = 1
            return licenzaPagamento;
        }
    }
}
