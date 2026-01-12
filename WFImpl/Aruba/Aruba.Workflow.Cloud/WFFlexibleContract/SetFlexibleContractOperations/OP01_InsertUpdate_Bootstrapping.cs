using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Linq;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;
using Aruba.Workflow.Cloud.Common;
using System.Transactions;
using Aruba.Technorail.DAL;

namespace Aruba.Workflow.Cloud.SetFlexibleContractOperations
{
    public class OP01_InsertUpdate_Bootstrapping : InsertUpdate_StepBase
    {
        const int IdArticolo_CloudComputing = 1643;
        const int IdArticolo_ServizioCloudConsuntivo = 5192;
        const int IDRivAna = 230;
        const int IDAliquotaIVA = 1; //IVA 22%
        const int IDTipoVendita = 2; //Attivazione Servizio Acquistato
        const int EUR_CurrencyId = 1;

        ArubaTechnorailDAL dal = new ArubaTechnorailDAL();

        TECHNO_CLOUD_ReadModelInterface TechnoCloudRMI;
        TECHNO_CLOUD_ModelInterface TechnoCloudMI;
        TECHNO_CUST_ReadModelInterface TechnoCustRMI;
        CUST_ReadModelInterface CustRM;
        TECHNO_COMM_ModelInterface TechnoCommMI;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        protected override int ErrorCode { get { return 500; } }

        public OP01_InsertUpdate_Bootstrapping(DTO.SetFlexibleContract_InsertUpdateContext parameter)
            : base(parameter)
        { }

        protected override void RunStep()
        {
            TechnoCloudMI = new TECHNO_CLOUD_ModelInterface(UserContext, dal);
            TechnoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            TechnoCustRMI = new TECHNO_CUST_ReadModelInterface(UserContext);
            TechnoCommMI = new TECHNO_COMM_ModelInterface(UserContext, dal);
            CustRM = new CUST_ReadModelInterface(UserContext);

            Context.ARUCompanyId = int.Parse(ConfigurationManager.AppSettings["CloudCompanyIdAruba"]);
            Context.ARECompanyId = GetARECompanyId();

            int? loginId = TechnoCustRMI.GetIDLoginByLogin(Context.Request.businessPartner.@ref.commercialContract.login);
            var loginRecord = TechnoCustRMI.GetLoginByLoginId(loginId.Value);
            
            
            Context.Login = loginRecord;

            if (loginRecord != null && loginRecord.IDAnagrafica != null)
            {
                var anagraficaRecord = TechnoCustRMI.GetAnagraficaDetails(loginRecord.IDAnagrafica.Value);
                Context.Anagrafica = new DTO.SetFlexibleContract_Anagrafica(anagraficaRecord);
            }


            if (Context.Request.IsUpdate())
            {
                Context.FlexibleContractId = int.Parse(Context.Request.@ref.id);
                Context.ValidFrom = Context.Request.startsOn;//contract.EffectiveDate;
                Context.ValidTo = Context.Request.expiresOn;//contract.ExpirationDate;
            }

            var cc = TechnoCloudRMI.GetActiveCloudComputing(loginId.Value);
            if (cc != null)
            {
                Context.CloudComputingId = cc.IDCloudComputing;
                return; //se esiste già il record mi fermo: non devo inserire neanche il fake order 
            }
                         
            if (Context.Request.IsUpdate())
            {
                //è richiesta una modifica. questa operation non deve venire eseguita.
                return;
            }

            try
            {
                using (var transaction = new TransactionScope())
                {
                    InsertCloudComputing(loginId.Value);
                    InsertFakeOrder(Context.CloudComputingId.Value, loginRecord.IDAnagrafica.Value);
                    InsertInvoiceData(Context.CloudComputingId.Value, loginRecord.IDAnagrafica.Value);

                    transaction.Complete();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public override void Reverse()
        { }

        private int GetARECompanyId()
        {
            var serviceManager = new ServiceReferences.ServiceManager();
            using (var wsOperator = serviceManager.GetWsOperatorClient())
            {
                var companies = wsOperator.GetCompanies();
                if (!companies.Success)
                    throw new Exception();

                return companies.Value.Single(c => c.Code == "ARE").CompanyId;
            }
        }

        private void InsertCloudComputing(int idLogin)
        {
            if (Context.CloudComputingId == null)
            {
                // InsertCloudComputing
                var cloudComputingId =
                    TechnoCloudMI.InsertCloudComputing(new DTO.CloudComputing
                    {
                        IDLogin = idLogin,
                        ServiceState = CloudServiceState.InActivation,
                        LanguageCode = null,
                        SMSAlert = false,
                        PaymentTypeId = int.Parse(Context.Request.pricing.paymentTerms),//Convert.ToInt32(ConfigurationManager.AppSettings["FlexibleContracts.DefaultTipoPagamento"]),
                        CompanyID = Context.ARECompanyId,
                        ParentCompanyID = Context.ARUCompanyId,
                        UserType = CloudComputingUserType.User
                    });

                Context.CloudComputingId = cloudComputingId;
            }
        }

        private void InsertFakeOrder(int idCloudComputing, int idAnagrafica)
        {
            var now = DateTime.Now;

            //Inserimento ordine fittizio
            var insertOrderResult =
                TechnoCommMI.InsertOrder(
                    IdArticolo_CloudComputing,
                    customerID: idAnagrafica,
                    paymentID: null,
                    paymentType: null,
                    orderDate: now,
                    activationDate: now,
                    expirationDate: null,
                    rivAna: IDRivAna,
                    ipAddress: ClientIP,
                    discarded: false,
                    convertionType: "NESSUNA",
                    previousService: "NESSUNO",
                    conversionArticleID: null,
                    dateOKFlag: true,
                    updateDate: null,
                    invoiceClosedFlag: true,
                    looseCreditFlag: false,
                    orderServiceArticleID: null,
                    orderedPackageID: null,
                    vatRateCodeID: IDAliquotaIVA,
                    currencyID: EUR_CurrencyId);

            if (insertOrderResult.ReturnValue <= 0)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ORDER_INSERT_FAILED.AddPar(insertOrderResult.DescErrore));

            Context.OrderId = insertOrderResult.ReturnValue;

            TechnoCloudMI.InsertCloudOrderDetail(new DTO.CloudComputingOrderDetail
            {
                OrderId = insertOrderResult.ReturnValue,
                OrderDate = now,
                RechargePrice = 0
            });

            TechnoCommMI.InsertItem(new DTO.ArubaOrderItem
            {
                OrderID = Context.OrderId,
                ArticleID = IdArticolo_ServizioCloudConsuntivo,
                SaleAreaID = (int)RM.AreaVendita.ContrattiCommerciali,
                AnagFatID = 0,
                AnagraphicCode = idAnagrafica,
                Description = "Consumo fittizio per attivazione flexible",
                UnitPrice = null,
                Price = 0,
                FuturePrice = null,
                Duration = 0,
                Quantity = 0,
                DismissFlag = false,
                EvadedFlag = false,
                EvadedDate = null,
                BeginDateCompetence = null,
                EndDateCompetence = null,
                Renew = 0,
                StatusArticleID = null,
                LinkID = idCloudComputing,
                TableNameLink = ConfigurationManager.AppSettings["Cloud.TableNameLink"],
                PaymentTypeId = null,
                InvoiceClosedFlag = true,
                ModifyType = 0,
                ConversionTypeId = 0,
                SaleTypeID = IDTipoVendita,
                SalePromotionTypeID = null,
                LooseCreditFlag = false,
                OrderedPackageID = null
            });
        }

        private void InsertInvoiceData(int idCloudComputing, int idAnagrafica)
        {
            var recordEx = CustRM.GetAnagraficaExtendedByIDAnagrafica(idAnagrafica);
            
            var insertServiceBillingResult =
                TechnoCommMI.InsertServiceBillingData(CloudHelper.ConvertAnagraphicDataToBillingData(recordEx));

            if (insertServiceBillingResult.ReturnValue < 0)
                throw new Exception(insertServiceBillingResult.DescErrore);

            var insertServiceOwnerResult =
                TechnoCommMI.InsertServiceOwnerData(CloudHelper.ConvertAnagraphicDataToOwnerData(recordEx));

            if (insertServiceOwnerResult.ReturnValue < 0)
                throw new Exception(insertServiceOwnerResult.DescErrore);

            var insertCorrelationResult = 
                TechnoCommMI.InsertCorrelationServiceData(new DTO.CorrelationServiceData
                {
                    ServiceTabName = ConfigurationManager.AppSettings["Cloud.TableNameLink"],
                    ServiceTabId = idCloudComputing,
                    ServiceBillingDataId = insertServiceBillingResult.ReturnValue,
                    ServiceOwnerDataId = insertServiceOwnerResult.ReturnValue
                });
            if (insertCorrelationResult.ReturnValue < 0)
                throw new Exception(insertCorrelationResult.DescErrore);
        }
    }
}
