using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using CBA = Aruba.ServiceReferences.CBA_ServiceReference;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    internal class OPPostCreateMandateSdd : OperationBase<CreateMandateSddRequest, CreateMandateSddResponse, NullWorkflowOperationValidator<CreateMandateSddRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPostCreateMandateSdd(CreateMandateSddRequest parameter) : base(parameter) { }

        private CUST_ReadModelInterface custReadModelInterface;

        public override void Run()
        {
            try
            {
                custReadModelInterface = new CUST_ReadModelInterface(UserContext);

                CBA.CBA_ServiceClient cbaClient = ServiceManager.Get_CBA_ServiceClient();

                CBA.CreateMandate_Request request = CreateRequest();
                CBA.CreateMandate_Response mandate = cbaClient.CreateMandate(request);

                //check mandate result
                if (mandate.Result_Data.Success == false)
                {
                    var errorCode = (CreateMandateSddResponseCode)mandate.Result_Data.Code;
                    switch (errorCode)
                    {
                        case CreateMandateSddResponseCode.Succes:
                            throw new WorkflowOperationException(MessageCodesPayment.ERR_POSTCREATEMANDATESDD_FAILED.AddPar(mandate.Result_Data.Message));
                        case CreateMandateSddResponseCode.IbanGenericFail:
                        case CreateMandateSddResponseCode.MandateIbanLengh:
                        case CreateMandateSddResponseCode.CountryCodeIncorrect:
                        case CreateMandateSddResponseCode.IbanChecksumFailed:
                            throw new WorkflowOperationException(MessageCodesPayment.VLD_POSTCREATEMANDATESDD_WRONGIBAN.AddPar(errorCode.ToString()));
                        case CreateMandateSddResponseCode.IbanDoesNotBelongToTheCustomer:
                        case CreateMandateSddResponseCode.MandateNotAvailableForLegalReasons:
                            throw new WorkflowOperationException(MessageCodesPayment.VLD_POSTCREATEMANDATESDD_IBANDOESNOTMATCHACCOUNTHOLDER.AddPar(errorCode.ToString()));
                        default:
                            throw new WorkflowOperationException(MessageCodesPayment.ERR_POSTCREATEMANDATESDD_FAILED.AddPar(errorCode.ToString()));
                    }
                }

                //map result
                Result = new CreateMandateSddResponse()
                {
                    MandateId = mandate.MandateId,
                    Result_Data = new CreateMandateSddResponse.ResultData()
                    {
                        Code = (CreateMandateSddResponseCode)mandate.Result_Data.Code,
                        Success = mandate.Result_Data.Success
                    }
                };

            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_POSTCREATEMANDATESDD_FAILED.AddPar(CreateMandateSddResponseCode.IbanGenericFail.ToString()))
                {
                    SystemException = e
                };
            }
        }

        private CBA.CreateMandate_Request CreateRequest()
        {
            return new CBA.CreateMandate_Request()
            {
                Company_ID = GetCompanyId(),
                Correlation_ID = new Guid(ParentWorkflow.Message.RequestID),
                User_IPAddress = ClientIP,
                User_Login = UserContext.UserName,
                Holder = GetCbaHolder(),
                SkipNotification = Parameter.SkipNotification,
                SddPaymentAccountHoldersCheckIban = Parameter.AccountHoldersCheckIban,
                Debtor = new CBA.CreateMandateDebtor()
                {
                    BicCode = Parameter.Debtor.BicCode ?? string.Empty,
                    BuildingNumber = Parameter.Debtor.BuildingNumber ?? string.Empty,
                    City = Parameter.Debtor.City,
                    CountryCode = Parameter.Debtor.CountryCode,
                    FiscalCode = !string.IsNullOrEmpty(Parameter.Debtor.FiscalCode) ? Parameter.Debtor.FiscalCode.ToUpper() : string.Empty,
                    Iban = !string.IsNullOrEmpty(Parameter.Debtor.Iban) ? Parameter.Debtor.Iban.ToUpper() : string.Empty,
                    Id = Parameter.Debtor.Id ?? string.Empty,
                    Name = Parameter.Debtor.Name,
                    PostalCode = Parameter.Debtor.PostalCode,
                    Province = Parameter.Debtor.Province,
                    Street = Parameter.Debtor.Street ?? string.Empty,
                    Type = (CBA.DebtorType)((int)Parameter.Debtor.Type)
                }
            };
        }

        private int GetCompanyId()
        {
            int? companyId = custReadModelInterface.Get_CerberoCompanyId_By_CompanyCode(UserContext.CompanyCode);

            if (companyId == null)
            {
                throw new WorkflowOperationException(MessageCodesCompany.ERR_COMPANY_CERBERO_NOT_EXISTS);
            }

            return companyId.Value;
        }

        private string GetCbaHolder()
        {
            string cbaHolder = UserContext.UserName;

            CustomerInfoContactData customerData = custReadModelInterface.GetCustomer(UserContext.CompanyCode, UserContext.UserName, null)?.ContactData;

            if (customerData != null)
            {
                cbaHolder = !string.IsNullOrWhiteSpace(customerData.BusinessName)
                    ? customerData.BusinessName
                    : $"{customerData.LastName} {customerData.FirstName}";
            }

            return cbaHolder;
        }

        public override void Reverse()
        {
        }
    }
}
