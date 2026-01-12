using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Attivation = Aruba.Business.ReadModel.AttivazioniResults;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.DTO;
using System.Configuration;
using System.IO;
using System.Xml;
using System.Reflection;
using System.Globalization;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class EXCreateKeyPleskLicense
    {
        public DTO.ProcessiLicenzePleskData Parameter { get; private set; }
        public ReadModel.WFExecProcessPleskLicense_DataProcessed Result { get; set; }

        public UserContext UserContext { get; set; }

        public EXCreateKeyPleskLicense(DTO.ProcessiLicenzePleskData processiLicenzePleskData, UserContext userContext )
        {
            Parameter = processiLicenzePleskData;
            UserContext = userContext;
        }

        public void Run()
        {
            //SetMsg("Inizio RUN");
            var technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);
            var ret = initResult(0);

            DTO.ProcessiLicenzePleskData processiLicenzePleskData = Parameter;

            if (processiLicenzePleskData.NumeroFase != null)
            {
                //SetMsg($"PhaseManagement da numero fase {processiLicenzePleskData.NumeroFase}");

                if (processiLicenzePleskData.NumeroTentativiEseguiti <= processiLicenzePleskData.NumeroTentativi)
                {
                    //SetMsg($"PhaseManagement con numero tentativi eseguiti {processiLicenzePleskData.NumeroTentativiEseguiti}");
                    ret = PhaseManagement(processiLicenzePleskData);
                }
                else
                {
                    ret = setResult(processiLicenzePleskData.NumeroFase.Value, false, PleskProcessStatus.Errore.ToString(),0, MessageCodesLicensePlesk.ERR_LICENSEPLESK_EXECMETHOD_STEP_MAXATTEMPTSEXCEEDED.Message);

                    technoPleskModelInterface.UpdateProcessoLicenzePlesk(processiLicenzePleskData.IDPleskLicense, (int)PleskProcessStatus.Errore, 0);
                }
            }
            else
            {
                //SetMsg($"PhaseManagement con numero fase null");
                ret = PhaseManagement(processiLicenzePleskData);
            }
            Result = ret;

            //SetMsg($"Fine run");
        }



        private ReadModel.WFExecProcessPleskLicense_DataProcessed PhaseManagement(DTO.ProcessiLicenzePleskData processiLicenzePleskData)
        {
            //SetMsg($"Inizio PhaseManagement");
            //var technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);
            int phaseNumber = Parameter.NumeroFase.GetValueOrDefault(0);
            var ret = initResult(phaseNumber);
            
            try
            {
                if (processiLicenzePleskData.NumeroFase != null)
                {
                    //SetMsg($"PhaseManagement - Numero fase {processiLicenzePleskData.NumeroFase}");
                    switch ((PleskPhases)processiLicenzePleskData.NumeroFase)
                    {
                        case PleskPhases.PhaseOne:
                            //SetMsg($"PhaseManagement - Fase 1");
                           
                            if (processiLicenzePleskData.Evaso.Value == false)
                            {
                                phaseNumber = 1;
                                //SetMsg($"PhaseManagement - {processiLicenzePleskData.Evaso.Value}");
                                //SetMsg($"PhaseManagement - init FirstPhase");
                                ret = FirstPhase(processiLicenzePleskData);
                                if (ret.Success)
                                {
                                    phaseNumber = 2;
                                    //SetMsg($"PhaseManagement - PhaseInizializzation fase 2");
                                    ret = PhaseInizializzation(idPleskLicense: processiLicenzePleskData.IDPleskLicense, phaseNumber: 2, modelBrokerRequest: "");
                                    if (ret.Success)
                                    {
                                        //SetMsg($"PhaseManagement - init SecondPhase");
                                        ret = SecondPhase(idPleskLicense: processiLicenzePleskData.IDPleskLicense);
                                    }
                                }
                                //else
                                //{
                                //    SetMsg($"PhaseManagement - Ritorno elaborazione prima fase {ret.Success} - IDPleskLicenses: {processiLicenzePleskData.IDPleskLicense}");
                                //}
                            }
                            else
                            {
                                phaseNumber = 2;
                                ret = PhaseInizializzation(idPleskLicense: processiLicenzePleskData.IDPleskLicense, phaseNumber: 2, modelBrokerRequest: "");
                                if (ret.Success)
                                {
                                    ret = SecondPhase(idPleskLicense: processiLicenzePleskData.IDPleskLicense);
                                }
                            }

                            break;
                        case PleskPhases.PhaseTwo:
                            phaseNumber = 2;
                            ret = SecondPhase(idPleskLicense: processiLicenzePleskData.IDPleskLicense);
                            break;
                    }
                }
                else
                {
                    //SetMsg($"PhaseManagement - Pre call PhaseInizializzation fase 1");
                    phaseNumber = 1;
                    ret = PhaseInizializzation(processiLicenzePleskData.IDPleskLicense, 1, "");
                    if (ret.Success)
                    {
                        //SetMsg($"PhaseManagement - Pre call FirstPhase");
                        ret = FirstPhase(processiLicenzePleskData);
                        if (ret.Success)
                        {
                            //SetMsg($"PhaseManagement - Pre call PhaseInizializzation fase 2");
                            phaseNumber = 2;
                            ret = PhaseInizializzation(idPleskLicense: processiLicenzePleskData.IDPleskLicense, phaseNumber: 2, modelBrokerRequest: "");
                            if (ret.Success)
                            {
                                //SetMsg($"PhaseManagement - Pre call SecondPhase");
                                ret = SecondPhase(idPleskLicense: processiLicenzePleskData.IDPleskLicense);
                            }
                        }
                    }
                    else
                    {
                        //SetMsg($"PhaseManagement - PhaseInizializzation non riporta true");
                        ret = setResult(phaseNumber, false, processiLicenzePleskData.StatoProcesso,0, "PhaseInizializzation non riporta true");
                    }

                }

            }
            catch (Exception ex)
            {
                //SetMsg($"PhaseManagement - Errore = {ex.Message}");
                ret = setResult(phaseNumber, false,processiLicenzePleskData.StatoProcesso, 0, ex.Message);
            }

            //SetMsg($"Fine PhaseManagement");

            return ret;
        }


        /// <summary>
        /// funzione check categoria Plesk e Plesk Smal Business
        /// </summary>
        private bool CheckCategoriaPlesk(int idTypePleskLicense)
        {
            var technoPleskReadModelInterface = new TECHNO_PLESK_ReadModelInterface(UserContext);

            return technoPleskReadModelInterface.CheckCategoriaPleskLicense(idTypePleskLicense);
        }

        private ReadModel.WFExecProcessPleskLicense_DataProcessed PhaseInizializzation(int idPleskLicense, int phaseNumber, string modelBrokerRequest)
        {
            //SetMsg($"Init PhaseInizializzation");
            var technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);
            var technoPleskReadModelInterface = new TECHNO_PLESK_ReadModelInterface(UserContext);

            var ret = initResult(phaseNumber);
            TransationResult tr = new TransationResult();

            try
            {
                var dettailPhase = technoPleskReadModelInterface.GetLicensePhase(idPleskLicense, phaseNumber);

                //SetMsg($"PhaseInizializzation - Letto GetLicensePhase");


                if (dettailPhase == null)
                {
                    //SetMsg($"PhaseInizializzation - dettailPhase = null");

                    DTO.PleskPhaseProces pleskPhaseProces = new DTO.PleskPhaseProces()
                    {
                        IDPleskLicense = idPleskLicense,
                        NumeroFase = phaseNumber,
                        ModelBrokerRequest = modelBrokerRequest
                    };

                    //SetMsg($"PhaseInizializzation - AddPleskPhase");

                    tr = technoPleskModelInterface.AddPleskPhase(pleskPhaseProces);

                    if (tr.ReturnValue > 0)
                    {
                        //SetMsg($"PhaseInizializzation - ReturnValue > 0  {tr.ReturnValue}");
                        ret.Success = true;
                    }
                    else
                    {
                        //SetMsg($"PhaseInizializzation - ReturnValue <= 0 = Err. {tr.DescErrore}");
                        ret.Success = false;
                        ret.ErrorDescription = tr.DescErrore;
                    }
                }
                else
                {
                    //SetMsg($"PhaseInizializzation - dettailPhase != null");
                    ret.Success = true;
                }
                
            }
            catch (Exception ex)
            {
                ret = setResult(phaseNumber, false, Parameter.StatoProcesso,0, ex.ToString());
                SetAttemptsStepsLicense(idPleskLicense, phaseNumber, ex.Message);
            }

            //SetMsg($"End PhaseInizializzation");
            return ret;

        }

        private void SetMsg(string msg)
        {
            var technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);
            //var ret = initResult(0);

            technoPleskModelInterface.AddMsg(msg);

        }

        private ReadModel.WFExecProcessPleskLicense_DataProcessed ConsolidatePhase(int idPleskLicense, int phaseNumber, string modelBrokerRequest, bool done, int numberOperations, string processingMessage)
        {
            var technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);
            var ret = initResult(phaseNumber);

            try
            {
                technoPleskModelInterface.UpdatePhasePleskLicense(idPleskLicense, phaseNumber, modelBrokerRequest, done == true ? 1 : 0, numberOperations, processingMessage);
                ret.Success = true;
            }
            catch (Exception ex)
            {
                ret = setResult(phaseNumber, false, Parameter.StatoProcesso,0, ex.Message);
            }

            return ret;
        }

        private ReadModel.WFExecProcessPleskLicense_DataProcessed SetAttemptsStepsLicense(int idPleskLicense, int phaseNumber, string processingMessage)
        {
            var technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);
            var ret = initResult(phaseNumber);
            try
            {
                technoPleskModelInterface.SetAttemptsStepsLicense(idPleskLicense, phaseNumber, processingMessage);
                ret.Success = true;
            }
            catch (Exception ex)
            {
                ret = setResult(phaseNumber, false,Parameter.StatoProcesso, 0, ex.Message);
            }
            return ret;
        }

        private ReadModel.WFExecProcessPleskLicense_DataProcessed SecondPhase(int idPleskLicense)
        {
            var technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);
            var technoPleskReadModelInterface = new TECHNO_PLESK_ReadModelInterface(UserContext);
            string statoProcesso = Parameter.StatoProcesso;
            var ret = initResult(2);

            int idLicenza = 0;
            

            technoPleskModelInterface.BeginTransaction();

            try
            {
                ReadModel.LicensePhase dettailPhaseOne = technoPleskReadModelInterface.GetLicensePhase(idPleskLicense, 1);


                if (dettailPhaseOne != null && dettailPhaseOne.Done)
                {
                    ReadModel.LicensePhase dettailPhaseTwo = technoPleskReadModelInterface.GetLicensePhase(idPleskLicense, 2);

                    DateTime dataInizioLicenza = dettailPhaseOne.ProcessingDate.GetValueOrDefault(DateTime.Now);
                    DateTime dataScadenzaLicenza = dataInizioLicenza.AddMonths(12);


                    DTO.CreatePleskLicensePhaseTwoDTO createPleskLicensePhaseTwoDTO = JsonSerializer.StringToObject<DTO.CreatePleskLicensePhaseTwoDTO>(dettailPhaseOne.ModelBrokerRequest);

                    //Inserisce licenza madre
                    TransationResult tResult = technoPleskModelInterface.InserisciLicenze(iDTipoLicenza: createPleskLicensePhaseTwoDTO.RequestCreateKey.IdTypeLicense,
                                                                                          codiceLicenza: createPleskLicensePhaseTwoDTO.LicensePleskResult.MainKeyNumber,
                                                                                          dataInizioLicenza: dataInizioLicenza,
                                                                                          dataScadenzaLicenza: dataScadenzaLicenza,
                                                                                          iDLicenzaMadre: null,
                                                                                          codiceAttivazione: createPleskLicensePhaseTwoDTO.LicensePleskResult.ProductKey);

                    idLicenza = tResult.ReturnValue;

                    //Inserisce le feature
                    foreach (var item in createPleskLicensePhaseTwoDTO.RequestCreateKey.IdTypeLicenseAddon)
                    {
                        technoPleskModelInterface.InserisciLicenze(iDTipoLicenza: item,
                                                                   codiceLicenza: createPleskLicensePhaseTwoDTO.LicensePleskResult.MainKeyNumber,
                                                                   dataInizioLicenza: dataInizioLicenza,
                                                                   dataScadenzaLicenza: dataScadenzaLicenza,
                                                                   iDLicenzaMadre: idLicenza,
                                                                   codiceAttivazione: null);
                    }


                    //Assegnazione della licenza
                    int serviceID = createPleskLicensePhaseTwoDTO.RequestCreateKey.ServiceID.HasValue ? createPleskLicensePhaseTwoDTO.RequestCreateKey.ServiceID.Value : 1;
                    technoPleskModelInterface.AssignLicense(idLicenza,
                                                            serviceID,
                                                            createPleskLicensePhaseTwoDTO.RequestCreateKey.NameTabService,
                                                            createPleskLicensePhaseTwoDTO.RequestCreateKey.OperatorAssignment,
                                                            createPleskLicensePhaseTwoDTO.RequestCreateKey.AssignedTo,
                                                            createPleskLicensePhaseTwoDTO.RequestCreateKey.IP);


                    technoPleskModelInterface.InserisciStoricoOperazioniLicenza(idLicenza,
                                                                                "ASSEGNAZIONE A SERVER",
                                                                                createPleskLicensePhaseTwoDTO.RequestCreateKey.OperatorAssignment,
                                                                                "OK",
                                                                                "");

                    ret = ConsolidatePhase(idPleskLicense, phaseNumber: 2, modelBrokerRequest: "", done: true, numberOperations: dettailPhaseTwo.NumberAttempts + 1, processingMessage: "");

                    if (ret.Success)
                    {
                        statoProcesso = PleskProcessStatus.Chiuso.ToString();
                        ret.StatoProcesso = statoProcesso;
                        technoPleskModelInterface.UpdateProcessoLicenzePlesk(idPleskLicense, (int)PleskProcessStatus.Chiuso, idLicenza);
                    }

                }

                if (ret.Success)
                {
                    technoPleskModelInterface.CommitTransaction();
                }
                else
                {
                    technoPleskModelInterface.RollbackTransaction();
                }

            }
            catch (Exception ex)
            {
                technoPleskModelInterface.RollbackTransaction();

                ret = setResult(2, false,statoProcesso, 0, ex.Message);

                SetAttemptsStepsLicense(idPleskLicense, 2, ex.Message);
            }

            return ret;

        }

        private ReadModel.WFExecProcessPleskLicense_DataProcessed FirstPhase(DTO.ProcessiLicenzePleskData procesPlesk)
        {
            

            string defaultOptions = string.Empty;
            string defaultOptionLease12 = string.Empty;
            string featurePlans = string.Empty;
            List<int> featurePlansList = new List<int>();

            //string kaLogin = ConfigurationManager.AppSettings["KALOGIN"];

            ReadModel.WFExecProcessPleskLicense_DataProcessed ret = new ReadModel.WFExecProcessPleskLicense_DataProcessed();

            int idPleskLicense = 0;

            try
            {
                TECHNO_PLESK_ModelInterface technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);
                TECHNO_PLESK_ReadModelInterface technoPleskReadModelInterface = new TECHNO_PLESK_ReadModelInterface(UserContext);

                ret = initResult(1);

                idPleskLicense = procesPlesk.IDPleskLicense;

                //SetMsg($"FirstPhase - idPleskLicense: {idPleskLicense}");

                string AccountType = ConfigurationManager.AppSettings["PLESK_ACCOUNT_FLAT"];

                //SetMsg($"FirstPhase - AccountType: {AccountType}");

                ReadModel.LicensePhase dettailPhase = technoPleskReadModelInterface.GetLicensePhase(idPleskLicense, 1);

                if (dettailPhase != null)
                {

                    //SetMsg($"FirstPhase - dettailPhase not null");
                    //ReadModel.ProcessiLicenzePleskData procesPlesk = technoPleskReadModelInterface.GetProcessiLicenzePlesk(idPleskLicense).FirstOrDefault();

                    var requestCreateKey = JsonSerializer.StringToObject<DTO.RequestCreateKey>(procesPlesk.ProcessBrokerRequest);

                    //SetMsg($"FirstPhase - requestCreateKey");

                    ReadModel.TypePleskLicenseDetail typeLicense = technoPleskReadModelInterface.GetTypePleskLicenseDetail(requestCreateKey.IdTypeLicense);

                    //SetMsg($"FirstPhase - typeLicense");

                    if (CheckCategoriaPlesk(typeLicense.IdTypeLicense))
                    {
                        defaultOptions = ";" + ConfigurationManager.AppSettings["DEFAULT_OPTIONS_NEW_LICENSE"];
                    }

                    //SetMsg($"FirstPhase - CheckCategoriaPlesk");

                    if (typeLicense.KeyType.Contains("PLESK-12"))
                    {
                        defaultOptionLease12 = ";" + ConfigurationManager.AppSettings["DEFAULT_OPTIONS_NEW_LICENSE_LEASE12"];
                    }

                    //SetMsg($"FirstPhase - typeLicense.KeyType.Contains('PLESK - 12')");

                    if (requestCreateKey.IdTypeLicenseAddon.Count() > 0)
                    {
                        foreach (int feature in requestCreateKey.IdTypeLicenseAddon)
                        {
                            featurePlansList.Add(feature);
                            var typeLicenseFeaturePlan = technoPleskReadModelInterface.GetTypePleskLicenseDetail(feature);

                            if (typeLicenseFeaturePlan != null)
                            {
                                featurePlans += ";" + typeLicenseFeaturePlan.KeyLicense;
                            }
                        }
                    }

                    //SetMsg($"FirstPhase - requestCreateKey.IdTypeLicenseAddon.Count(): {requestCreateKey.IdTypeLicenseAddon.Count()}");

                    Attivazioni.AttivazioniSoapClient client = new Attivazioni.AttivazioniSoapClient("AttivazioniSoap12");
                    client.InnerChannel.OperationTimeout = TimeSpan.FromSeconds(80);
                    var retXml = new Attivazioni.returnValues();

                    //SetMsg($"FirstPhase - instanzio AttivazioniSoap12");

                    if (typeLicense.IsLease)
                    {
                        retXml = client.createKey_MultiAcc(requestCreateKey.IP, AccountType, typeLicense.KeyType, featurePlans + defaultOptionLease12, "billing");
                    }
                    else
                    {
                        retXml = client.createKey_MultiAcc(requestCreateKey.IP, AccountType, typeLicense.KeyType, featurePlans + defaultOptions, "purchase");
                    }

                    //SetMsg($"FirstPhase - call createKey_MultiAcc");

                    if (retXml.ErrorNumber == "0")
                    {
                        //SetMsg($"FirstPhase - retXml.ErrorNumber == 0 : {retXml.ErrorNumber}");

                        Attivation.LicensePleskResult licensePleskResult = DeserializeCreatePleskLicenseResult(retXml.returnValue);

                        //SetMsg($"FirstPhase - DeserializeCreatePleskLicenseResult");

                        //SetMsg($"FirstPhase - licensePleskResult.ResultCode: {licensePleskResult.ResultCode}");

                        if (licensePleskResult.ResultCode == 100 || licensePleskResult.ResultCode == 101)
                        {
                            

                            licensePleskResult.featurePlansList = featurePlansList;
                            DTO.CreatePleskLicensePhaseTwoDTO createPleskLicensePhaseTwoDTO = new DTO.CreatePleskLicensePhaseTwoDTO()
                            {
                                RequestCreateKey = requestCreateKey,
                                TypePleskLicenseDetail = typeLicense,
                                LicensePleskResult = licensePleskResult
                            };

                            var modelBrokerRequest = JsonSerializer.ObjectToString<DTO.CreatePleskLicensePhaseTwoDTO>(createPleskLicensePhaseTwoDTO);

                            //SetMsg($"FirstPhase - serialize oggetto createPleskLicensePhaseTwoDTO");

                            ret = ConsolidatePhase(idPleskLicense: idPleskLicense, phaseNumber: 1, modelBrokerRequest: modelBrokerRequest, done: true, numberOperations: dettailPhase.NumberAttempts + 1, processingMessage: "");

                            //SetMsg($"FirstPhase - termimata call ConsolidatePhase");

                            //SetMsg($"FirstPhase - ret ConsolidatePhase: {ret.Success}");


                        }
                        else
                        {
                            SetAttemptsStepsLicense(idPleskLicense, 1, $"Result code PleskLicense: {licensePleskResult.ResultCode} - {licensePleskResult.ResultDesc}");
                            ret.Success = false;
                            ret.ErrorCode = licensePleskResult.ResultCode;
                            ret.ErrorDescription = licensePleskResult.ResultDesc;

                            //SetMsg($"FirstPhase - licensePleskResult.ResultCode se diverso da 100 o 101: {licensePleskResult.ResultCode} - {licensePleskResult.ResultDesc}");
                        }
                    }
                    else
                    {
                        ret.ErrorCode = Convert.ToInt32(retXml.ErrorNumber);
                        ret.ErrorDescription = retXml.ErrorDescription;
                    }
                }
                else
                {
                    //SetMsg($"FirstPhase - dettailPhase = null");
                    throw new Exception("Dettaglio fase non trovata.");
                }


                // end phase one
            }
            catch (Exception ex)
            {
                SetAttemptsStepsLicense(idPleskLicense, 1, ex.Message);
                ret = setResult(1, false,Parameter.StatoProcesso, 0, ex.Message);
            }

            //SetMsg($"FirstPhase - Fine prima fase = Success: {ret.Success.ToString() + " IDPleskLicense:" + ret.IDPleskLicense.ToString() + " MethodName:" + ret.MethodName}");

            return ret;

        }

        private Attivation.LicensePleskResult DeserializeCreatePleskLicenseResult(string xmlReturnValue)
        {
            Attivation.LicensePleskResult licensePleskResult = new Attivation.LicensePleskResult();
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

                        if (propertyActive == "ResultStatusCode")
                        {
                            if (int.TryParse(it.InnerText, out outResult))
                            {
                                dataXmlInsert[propertyActive] = it.InnerText;
                                propertyActive = "";
                            }

                        }
                        else if (propertyActive == "AttivationCode")
                        {
                            if (!int.TryParse(it.InnerText, out outResult))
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

                if (item.Key == "AdditionalKeysNumbers")
                {
                    List<string> addkey = new List<string>();
                    if (item.Value != string.Empty)
                    {
                        addkey.Add(item.Value);
                        prop.SetValue(licensePleskResult, addkey);
                    }
                }
                else
                {
                    int outResult = 0;
                    DateTimeOffset dtResult;

                    if (int.TryParse(item.Value, out outResult))
                    {
                        prop.SetValue(licensePleskResult, outResult);
                    }
                    else if (DateTimeOffset.TryParseExact(item.Value, "yyyyMMddTHH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dtResult))
                    {
                        prop.SetValue(licensePleskResult, dtResult.DateTime);
                    }
                    else
                    {
                        prop.SetValue(licensePleskResult, item.Value);
                    }
                }
            }

            return licensePleskResult;
        }

        private ReadModel.WFExecProcessPleskLicense_DataProcessed initResult(int phaseNumber)
        {
            var result = new ReadModel.WFExecProcessPleskLicense_DataProcessed()
            {
                IDPleskLicense = Parameter.IDPleskLicense,
                MethodName = Parameter.Metodo,
                StatoProcesso = Parameter.StatoProcesso,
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
                StatoProcesso = statoProcesso,
                PhaseNumber = phaseNumber,
                Success = isStepOk,
                ErrorCode = isStepOk ? null : errorCode,
                ErrorDescription = isStepOk ? null : errorDescription
            };
            return result;
        }


    }
}
