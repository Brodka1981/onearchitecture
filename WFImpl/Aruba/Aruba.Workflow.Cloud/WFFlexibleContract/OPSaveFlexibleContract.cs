using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud.Common;
using System.Linq;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPSaveFlexibleContract :
        OperationBase<DTO.CloudFlexibleContract, RM.SaveFlexibleContractResult, NullWorkflowOperationValidator<DTO.CloudFlexibleContract>>
    {
        COMM_ReadModelInterface CommRMI;
        CUST_ReadModelInterface CustRMI;
        TECHNO_CLOUD_ModelInterface TechnoCloudMI;
        TECHNO_COMM_ModelInterface TecnhoCommMI;
        TECHNO_CLOUD_ReadModelInterface TechnoCloudRMI;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSaveFlexibleContract(DTO.CloudFlexibleContract parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new RM.SaveFlexibleContractResult() { Success = true };

            CommRMI = new COMM_ReadModelInterface(UserContext);
            CustRMI = new CUST_ReadModelInterface(UserContext);
            TechnoCloudMI = new TECHNO_CLOUD_ModelInterface(UserContext);
            TecnhoCommMI = new TECHNO_COMM_ModelInterface(UserContext);
            TechnoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(UserContext);

            try
            {
                var idLogin = CommRMI.GetIDLoginByLogin(Parameter.Login);
                var ccRecords = TechnoCloudRMI.GetCloudComputingByIdLogin(idLogin);

                if (ccRecords.Any(cc => cc.ServiceState == RM.Enums.CloudServiceState.InActivation))
                {
                    //eccezione: già in attivazione..
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_FLEXIBLECONTRACT_ALREADY_EXISTS);
                }

                var activeCloudComputingId = ccRecords.FirstOrDefault(cc => cc.ServiceState == RM.Enums.CloudServiceState.Active)?.IDCloudComputing;

                //rimane solo da attivare il flexible contract
                Result.InsertedFlexibleContractId = CreateNewFlexibleContract(activeCloudComputingId);

            }
            catch
            {
                Result.Success = false;
                throw;
            }
        }

        int CreateNewFlexibleContract(int? cloudComputingId)
        {
            int flexibleContractId;

            var loginID = CommRMI.GetIDLoginByLogin(Parameter.Login);

            var customer = CustRMI.GetCustomer(Parameter.Login, null);
            var IDAnagrafica = int.Parse(customer.CustomerCode);

            var anagraphicData = CustRMI.GetAnagraficaExtendedByIDAnagrafica(IDAnagrafica);

            int? companyID = null;
            if (cloudComputingId == null)
            {
                //dovrò creare un nuovo cloud computing, quindi mi serve sapere la company id.
                companyID = TechnoCloudRMI
                    .GetCloudCompaniesSettings()
                    .First(cs => cs.CompanyPrefixCode == Parameter.CompanyCode)
                    .CompanyID;
            }

            var initialParameters =
                JsonSerializer.StringToObject<RM.FlexibleContractInitialParameters>(Parameter.InitialParameters);

            using (var transation = new TransactionScope())
            {

                if (cloudComputingId != null)
                {
                    //aggiorno il payment type id
                    TechnoCloudMI.UpdateCloudComputing(cloudComputingId.Value, initialParameters.PaymentTypeID);
                }
                else
                {
                    // ----------------------------------------------------------------------------
                    // --------------------Cloud Computing-----------------------------------------
                    // ----------------------------------------------------------------------------
                    var newCCDTO = new DTO.CloudComputing
                    {
                        IDLogin = loginID,
                        ServiceState = CloudServiceState.InActivation,
                        ThresholdAlertSMS = 5,
                        LanguageCode = Parameter.LanguageCode,
                        SMSAlert = false,
                        CompanyID = companyID,
                        ParentCompanyID = null,
                        UserType = CloudComputingUserType.User,
                        PaymentTypeId = initialParameters.PaymentTypeID
                    };

                    cloudComputingId = TechnoCloudMI.InsertCloudComputing(newCCDTO);

                    //----------------------------------------------------------------------------
                    //---------------Billing and Owner Data---------------------------------------
                    //----------------------------------------------------------------------------
                    //Insert Invoice data
                    var billingDataId = 0;
                    DTO.ServiceBillingData billingData = null;

                    billingData = CloudHelper.ConvertAnagraphicDataToBillingData(anagraphicData);


                    var retBillingData = TecnhoCommMI.InsertServiceBillingData(billingData);
                    if (retBillingData.ReturnValue > 0)
                    {
                        billingDataId = retBillingData.ReturnValue;
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_BILLING_DATA_INSERT_FAILED.AddPar(retBillingData.DescErrore));
                    }

                    //Insert Owner data
                    var ownerDataId = 0;
                    DTO.ServiceOwnerData ownerData = null;

                    ownerData = CloudHelper.ConvertAnagraphicDataToOwnerData(anagraphicData);

                    var retOwnerData = TecnhoCommMI.InsertServiceOwnerData(ownerData);
                    if (retOwnerData.ReturnValue > 0)
                    {
                        ownerDataId = retOwnerData.ReturnValue;
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_OWNER_DATA_INSERT_FAILED.AddPar(retOwnerData.DescErrore));
                    }

                    //Insert correlation
                    var correlationServiceData = new DTO.CorrelationServiceData()
                    {
                        ServiceBillingDataId = billingDataId,
                        ServiceOwnerDataId = ownerDataId,
                        ServiceTabId = cloudComputingId.Value,
                        ServiceTabName = "CloudComputing"
                    };
                    var retCorrelationServiceData = TecnhoCommMI.InsertCorrelationServiceData(correlationServiceData);

                    if (retCorrelationServiceData.ReturnValue <= 0)
                    {
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CORRELATION_SERVICE_DATA_INSERT_FAILED.AddPar(retCorrelationServiceData.DescErrore));
                    }
                }


                flexibleContractId = TechnoCloudMI.CreateFlexibleContract(
                        cloudComputingId.Value,
                        Parameter.InvoiceFrequency,
                        Parameter.Note,
                        Parameter.OperatorName,
                        Parameter.InitialParameters,
                        Parameter.ContractCode,
                        Parameter.OfferCode,
                        Parameter.MonthsContractDuration,
                        Parameter.HideContractInCustomerArea);

                transation.Complete();
            }

            return flexibleContractId;
        }


        public override void Reverse()
        { }
    }
}
