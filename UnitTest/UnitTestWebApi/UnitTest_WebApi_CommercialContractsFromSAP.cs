using Aruba.WebApi.Operator.Controllers.CommercialContract;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net.Http;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_CommercialContractsFromSAP : UnitTest_WebApi_Base<CommercialContractController>
    {

        [TestMethod]
        public void Test_PostCommercialContractFromSAP()
        {
            var contract = new DTO.CommercialContractFromSAP()
            {
                id =null,
                xCorrelationId= new Guid().ToString(),
                changeType= "-2",
                updatedOn= DateTime.Today,
                sentOn=DateTime.UtcNow,
                forceNewVersion=false,
                contractCode= "Test_sap02",
                contractVersion="1",
                placedOn = System.DateTime.Parse("2022-02-21 00:00:00.000"),
                startsOn= null,
                expiresOn= null,
                monthsContractDuration = 3,
                automaticRenewal=false,
                monthsRenewalDuration=0,
                paymentTerms="116",
                oneTimePaymentTerms="116",
                period="1",
                currencyCode="EUR",
                sapBpCode= "10841898",
                sapCaCode= "10841898",
                legacyRegistryId = "10841898",
                legacyLogin= "10294816",
                aru= "ARU-10295816",
                positions = new List<DTO.PositionDetails>
                {
                    new DTO.PositionDetails
                    {   
                        packageId= 0,
                        orderArticleId= 35,
                        itemArticleId = 1674,
                        osaId=0,
                        sapPosition = "000010",
                        sapMaterialNo="sapMaterialNoxxxx",
                        operationType=String.Empty,
                        materialType="package",
                        contractReference=string.Empty,
                        contractReferencePosition=String.Empty,
                        positionReference=null,
                        description = "Basic 1.2",
                        configuration= new List<DTO.SAPMaterialConfiguration>(),
                        salesType="renewal",
                        recurring=false,
                        startsOn=null,
                        endsOn=null,
                        qty = 1,
                        unitOfMeasure="PZ",
                        unaTantumUnitPrice=(Decimal)0.00,
                        recurringUnitPrice=(Decimal)45.00,
                        monthlyPrice = (Decimal)15.00,
                        priceDetail= false,
                        qtyPriceRef=100,
                        serviceType="1",
                        items = new List<DTO.SAPItemDetails>
                        {
                            new DTO.SAPItemDetails
                            {
                                packageId= 0,
                                orderArticleId= 35,
                                itemArticleId = 1672,
                                osaId=0,
                                sapPosition = "000020",
                                sapMaterialNo="sapMaterialNoxxxx",
                                operationType=String.Empty,
                                materialType="master",
                                contractReference=string.Empty,
                                contractReferencePosition=String.Empty,
                                parentPosition="000010",
                                positionReference=null,
                                description ="Basic 1.2 - Hardware",
                                configuration= new List<DTO.SAPMaterialConfiguration>(),
                                salesType="renewal",
                                recurring=false,
                                startsOn=null,
                                endsOn=null,
                                qty = 1,
                                unitOfMeasure="PZ",
                                unaTantumUnitPrice = (Decimal)0.00,
                                recurringUnitPrice=(Decimal)0.00,
                                monthlyPrice = (Decimal)0.00,
                                priceDetail= false,
                                qtyPriceRef=100,
                                serviceType="1"
                            },
                            new DTO.SAPItemDetails
                            {
                                packageId= 0,
                                orderArticleId= 35,
                                itemArticleId = 1678,
                                osaId=0,
                                sapPosition = "000030",
                                sapMaterialNo="sapMaterialNoxxxx",
                                operationType=String.Empty,
                                materialType="item",
                                contractReference=string.Empty,
                                contractReferencePosition=String.Empty,
                                parentPosition="000010",
                                positionReference=null,
                                description ="Banda 10 Mbit/s FLAT",
                                configuration= new List<DTO.SAPMaterialConfiguration>(),
                                salesType="renewal",
                                recurring=false,
                                startsOn=null,
                                endsOn=null,
                                qty = 1,
                                unitOfMeasure="PZ",
                                unaTantumUnitPrice = null,
                                recurringUnitPrice=(Decimal)0.00,
                                monthlyPrice = (Decimal)0.00,
                                priceDetail= false,
                                qtyPriceRef=100,
                                serviceType="1"
                            },
                            new DTO.SAPItemDetails
                            {
                                packageId= 0,
                                orderArticleId= 35,
                                itemArticleId = 2582,
                                osaId=0,
                                sapPosition = "000040",
                                sapMaterialNo="sapMaterialNoxxxx",
                                operationType=String.Empty,
                                materialType="item",
                                contractReference=string.Empty,
                                contractReferencePosition=String.Empty,
                                parentPosition="000010",
                                positionReference=null,
                                description ="connettività flat 10 Mbit/s (garantiti 100%)",
                                configuration= new List<DTO.SAPMaterialConfiguration>(),
                                salesType="renewal",
                                recurring=false,
                                startsOn=null,
                                endsOn=null,
                                qty = 1,
                                unitOfMeasure="PZ",
                                unaTantumUnitPrice = null,
                                recurringUnitPrice=(Decimal)0.00,
                                monthlyPrice = (Decimal)0.00,
                                priceDetail= false,
                                qtyPriceRef=100,
                                serviceType="1"
                            },
                            new DTO.SAPItemDetails
                            {
                                packageId= 0,
                                orderArticleId= 35,
                                itemArticleId = 1325,
                                osaId=0,
                                sapPosition = "000050",
                                sapMaterialNo="sapMaterialNoxxxx",
                                operationType=String.Empty,
                                materialType="item",
                                contractReference=string.Empty,
                                contractReferencePosition=String.Empty,
                                parentPosition="000010",
                                positionReference=null,
                                description ="Hard Disk 160GB SATA",
                                configuration= new List<DTO.SAPMaterialConfiguration>(),
                                salesType="renewal",
                                recurring=false,
                                startsOn=null,
                                endsOn=null,
                                qty = 1,
                                unitOfMeasure="PZ",
                                unaTantumUnitPrice = null,
                                recurringUnitPrice=(Decimal)0.00,
                                monthlyPrice = null,
                                priceDetail= false,
                                qtyPriceRef=100,
                                serviceType="1"
                            }
                        }
                    }
                },
                texts= new List<DTO.SAPTextDetails>(),
                notes=new List<DTO.SAPNoteDetails>(),
                documents=new List<DTO.SAPDocumentDetails>()
            };

            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCommercialContractFromSAP");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.PostCommercialContractFromSAP(contract);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        
        [TestMethod]
        public void Test_PostCommercialContractFromSAP_OK()
        {
            var contract = new DTO.CommercialContractFromSAP()
            {
                id = "1396",
                xCorrelationId = "B95C1BE7-6397-4495-8107-4465541CF28E",
                changeType = "2",
                updatedOn = DateTime.Today,
                sentOn = DateTime.UtcNow,
                forceNewVersion = false,
                contractCode = "01S_Test_SAP_06",
                contractVersion = "1",
                placedOn = System.DateTime.Parse("2022-11-21 00:00:00.000"),
                startsOn = System.DateTime.Parse("2022-11-21 00:00:00.000"),
                expiresOn = System.DateTime.Parse("2023-02-21 00:00:00.000"),
                monthsContractDuration = 3,
                automaticRenewal = false,
                monthsRenewalDuration = 0,
                paymentTerms = "116",
                oneTimePaymentTerms = "116",
                period = "1",
                currencyCode = "EUR",
                sapBpCode = "10841898",
                sapCaCode = "10841898",
                legacyRegistryId = "10841898",
                legacyLogin = "10294816",
                aru = "ARU-10295816",

                positions = new List<DTO.PositionDetails> {
                    new DTO.PositionDetails {
                        /*
                        
                      
                           
                        
                        
                       
                       
                         */
                        packageId = null,
                        orderArticleId= 35,
                        itemArticleId=1674,
                        osaId = null,
                        sapPosition = "000010", 
                        sapMaterialNo="sapMaterialNoxxxx",
                        operationType= "M",
                        materialType="package",
                        contractReference= null,
                        contractReferencePosition= null,
                        positionReference=null,
                        description = "Basic 1.2",
                        configuration= new List<DTO.SAPMaterialConfiguration>(),
                        salesType="renewal",
                        recurring=false,
                        startsOn=null,
                        endsOn=null,
                        qty = 1,
                        unitOfMeasure="PZ",
                        unaTantumUnitPrice=(Decimal)0.00,
                        recurringUnitPrice=(Decimal)150.00,
                        monthlyPrice = (Decimal)50.00,
                        priceDetail= true,
                        qtyPriceRef=100,
                        serviceType="1",
                        items = new List<DTO.SAPItemDetails>{ 
                            new DTO.SAPItemDetails {
                                packageId= 0,
                                orderArticleId= 35,
                                itemArticleId = 1325,
                                osaId=0,
                                sapPosition = "000040",
                                sapMaterialNo="sapMaterialNoxxxx",
                                operationType="A",
                                materialType="item",
                                contractReference=string.Empty,
                                contractReferencePosition=String.Empty,
                                parentPosition="000010",
                                positionReference=null,
                                description ="Hard Disk 160GB SATA",
                                configuration= new List<DTO.SAPMaterialConfiguration>(),
                                salesType="renewal",
                                recurring=false,
                                startsOn=System.DateTime.Parse("2022-12-01 00:00:00.000"),
                                endsOn=null,
                                qty = 2,
                                unitOfMeasure="PZ",
                                unaTantumUnitPrice = (Decimal)0.00,
                                recurringUnitPrice=(Decimal)150.00,
                                monthlyPrice = (Decimal)50.00,
                                priceDetail= false,
                                qtyPriceRef=100,
                                serviceType="1"                               
                            },
                            new DTO.SAPItemDetails {
                                packageId= 0,
                                orderArticleId= 35,
                                itemArticleId = 1672,
                                osaId=0,
                                sapPosition = "000020",
                                sapMaterialNo="sapMaterialNoxxxx",
                                operationType=null,
                                materialType="master",
                                contractReference=string.Empty,
                                contractReferencePosition=String.Empty,
                                parentPosition="000010",
                                positionReference=null,
                                description ="Basic 1.2 - Hardware",
                                configuration= new List<DTO.SAPMaterialConfiguration>(),
                                salesType="renewal",
                                recurring=false,
                                startsOn=null,
                                endsOn=null,
                                qty = 1,
                                unitOfMeasure="PZ",
                                unaTantumUnitPrice = (Decimal)0.00,
                                recurringUnitPrice=(Decimal)0.00,
                                monthlyPrice = (Decimal)0.00,
                                priceDetail= false,
                                qtyPriceRef=100,
                                serviceType="1"
                            },
                            new DTO.SAPItemDetails {
                                packageId= 0,
                                orderArticleId= 35,
                                itemArticleId = 2582,
                                osaId=0,
                                sapPosition = "000030",
                                sapMaterialNo="sapMaterialNoxxxx",
                                operationType=null,
                                materialType="item",
                                contractReference=string.Empty,
                                contractReferencePosition=String.Empty,
                                parentPosition="000010",
                                positionReference=null,
                                description ="connettività flat 10 Mbit/s (garantiti 100%)",
                                configuration= new List<DTO.SAPMaterialConfiguration>(),
                                salesType="renewal",
                                recurring=false,
                                startsOn=null,
                                endsOn=null,
                                qty = 1,
                                unitOfMeasure="PZ",
                                unaTantumUnitPrice = (Decimal)0.00,
                                recurringUnitPrice=(Decimal)0.00,
                                monthlyPrice = (Decimal)0.00,
                                priceDetail= false,
                                qtyPriceRef=100,
                                serviceType="1"
                            }
                        }
                    }
                }
            };
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCommercialContractFromSAP");
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.PostCommercialContractFromSAP(contract);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void Test_PutCommercialContractFromSAPSetRetryExecution_OK()
        {
            var contract = new DTO.CommercialContractFromSAPSetRetryExecutionRequest
            {
                IDRichiesta = 24,
                IsReset = true

            };
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutCommercialContractFromSAPSetRetryExecution");
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.PutCommercialContractFromSAPSetRetryExecution(contract);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Test_DeleteSAPRequest_OK()
        {
            var request = new DTO.CommercialContractFromSAPDeleteRequest
            {
                IDRichiesta = 202

            };
            // Configure controller
            ConfigureController(HttpMethod.Delete, "DeleteSAPRequest");
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.DeleteSAPRequest(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PutCommContractSAPPreparaExport()
        {
            DTO.CommercialContractSAPPreparaExportRequest param = new DTO.CommercialContractSAPPreparaExportRequest { 
                IsToPrepare= false,
                IsToExport=true,
                IsToValidate=true,
                IsCloudServices=false,
                ProcessByCondition = false,
                ContractsIDToProcess = new List<int>(),
                SearchConditionToProcess =new DTO.CommercialContractSAPSearchCondition {
                    PartitaIva =null,
                    RagioneSociale = null,
                    Login = null,
                    ContractCode = null,
                    ContractCodeList = "CRM2018BA0080",//"SS-020223-1005",//"1126",
                    OrderId = null,
                    MultiOrderId = null,
                    SalesOperatorAddressId = null,
                    IsCloudServices=false,
                    IDStatiPreparazione = null,
                    IDStatiExport = null,
                    ExportDateFrom = null,
                    ExportDateTo = null
                }
            };
            param.ContractsIDToProcess.Add(688);
            //param.ContractsIDToProcess.Add(856);
            //param.ContractsIDToProcess.Add(955);

            // Configure controller
            ConfigureController(HttpMethod.Put, "PutCommContractSAPPreparaExport");
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            // Call WebAPI
            var apiResponse = Controller.PutCommContractSAPPreparaExport(param);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }
        [TestMethod]
        public void Test_PutCommContractSAPResetPrepara_OK()
        {
            var paramData = new DTO.CommercialContractSAPResetPreparaRequest
            {
                IDExport = 3,
                IDContratto=1044,
                IDVersione=1

            };
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutCommContractSAPResetPrepara");
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.PutCommContractSAPResetPrepara(paramData);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void Test_GetCommContractSAPRichieste()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCommContractSAPRichieste");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int? idRichiesta = null;
            int? idOperazione = null;
            int? idContratto = null;
            int? idVersione = null;
            string codiceContratto = null; 
            int? codiceOperazione = null;
            string operazione = null;
            int? idLogin = null;
            int? idAnagrafica = null;
            string idStatiRichiesta = null;
            string sortBy = null;
            string sortMode = null;
            int? limit = null;

            //idStatiRichiesta="-1,0,1"; 
            //idStatiRichiesta="-1"; //Errore
            //idStatiRichiesta="0"; // Aperta
            //idStatiRichiesta="1"; //Eseguita
            /*
            sortBy ="IDRichiesta";
            sortBy ="StatoRichiesta";
			sortBy ="Operazione";
			sortBy ="Eseguita";
			sortBy ="DataRichiesta";
			sortBy ="DataInizioElaborazione";
			sortBy ="DataAggiornamentoElaborazione";
			sortBy ="DataInizio";
			sortBy ="DataAggiornamento";
            */
            /*
            sortMode = "ASC";
            sortMode = "DESC";
            */
            // Call WebAPI
            var apiResponse = Controller.GetCommContractSAPRichieste(idRichiesta,idOperazione,idContratto,idVersione,codiceContratto,codiceOperazione,operazione,idLogin,idAnagrafica,idStatiRichiesta,sortBy,sortMode,limit);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCommContractSAPRichiestePaginate()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCommContractSAPRichiestePaginate");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            string ragioneSociale = null;
            string login = null;
            int? iDOperazione = null;
            string codiceContratto = null;
            string iDStatiRichiesta = null;
            string sortBy = null;
            string sortMode = null;
            int? currentPage = 1;
            int? pageSize = 1;
            /*
            sortBy ="CodiceContratto";
            sortBy ="RagioneSociale";
            sortBy ="StatoRichiesta";
            sortBy ="Operazione";
            sortBy ="Eseguita";
            sortBy ="DataRichiesta";
            sortBy ="DataInizioElaborazione";
            sortBy ="DataAggiornamentoElaborazione";
            sortBy ="DataInizio";
            sortBy ="DataAggiornamento";
            */
            /*
            sortMode = "ASC";
            sortMode = "DESC";
            */
            // Call WebAPI
            var apiResponse = Controller.GetCommContractSAPRichiestePaginate(ragioneSociale, login, iDOperazione, codiceContratto, iDStatiRichiesta, sortBy, sortMode, currentPage, pageSize);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCommContractSAPSequenzaEsecuzione()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCommContractSAPSequenzaEsecuzione");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
     
            int? idRichiesta = null;
            int? idSequenza = null;
            
            // Call WebAPI
            var apiResponse = Controller.GetCommContractSAPSequenzaEsecuzione(idRichiesta, idSequenza);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void Test_GetCommContractSAPSequenzaEsecuzioneOperazioni()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCommContractSAPSequenzaEsecuzioneOperazioni");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int? idRichiesta = null;
            int? idSequenza = null;

            // Call WebAPI
            var apiResponse = Controller.GetCommContractSAPSequenzaEsecuzioneOperazioni(idRichiesta, idSequenza);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCommContractSAPOperazioni()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCommContractSAPOperazioni");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int? idOperazione = null;
            int? codiceOperazione = null;
            string operazione = null;

            // Call WebAPI
            var apiResponse = Controller.GetCommContractSAPOperazioni(idOperazione, codiceOperazione, operazione);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void Test_GetCommContractSAPStatiRichieste()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCommContractSAPStatiRichieste");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int? idStatoRichiesta = null;
            bool? isOpen = null;
            bool? isClosed = null;
            bool? isFailed = null;

            // Call WebAPI
            var apiResponse = Controller.GetCommContractSAPStatiRichieste(idStatoRichiesta, isOpen, isClosed, isFailed);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void Test_GetCommercialContractServiceItemPreviousEvasionDetail()
        {
            var contractId = 1948;
            Aruba.Interfaces.ReadModel.TECHNO_COMM_ReadModelInterface readModelInterface = new Aruba.Interfaces.ReadModel.TECHNO_COMM_ReadModelInterface(null);
            var contract = readModelInterface.GetCommercialContract(contractId, null);
            string contractCode =contract.ContractCode;
            int versionId=contract.ContractVersionId.GetValueOrDefault(1);
            SAPHelpers SapHelper = new SAPHelpers();
            var apiResponse = SapHelper.GetCommercialContractServiceItemPreviousEvasionDetail(contractCode,versionId);
            Assert.IsTrue(apiResponse.Count>0, "Web api error: {0}", "error");
        }
        [TestMethod]
        public void Test_GetSearchSAPLookup()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSearchSAPLookup");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetSearchSAPLookup();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void Test_CallbackSAPKeyCloak()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "SendCallbackToSAP");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            DTO.CommercialContractFromSAP_Response data = new DTO.CommercialContractFromSAP_Response();

            data.aru = "123456";
            data.contractCode = "123456";
            data.contractVersion = "";
            data.id = "123456";
            data.login = "xxx@xxx.it";
            data.positions = new List<DTO.SAPPositionDetails>();
            data.registryId = "123456";
            data.success = true;
            data.validFrom = DateTime.UtcNow.Date;
            data.validTo = DateTime.UtcNow.Date;
            data.xCorrelationId = "123";
            data.errors = new List<DTO.ValidationResult>();

        // Call WebAPI
        var apiResponse = Controller.SendCallbackToSAP(data);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
