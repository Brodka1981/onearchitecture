using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Interfaces.Esecurity;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.Import;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class WFImportSpidServices : WorkflowBase<WFPostImportSpidServiceRequest, WFImportSpidServicesResult, WFImportSpidServicesValidator>
    {
        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps() { return new ObservableCollection<IOperationBase>(); }

        public WFImportSpidServices(MessageBrokerRequest message) : base(message)
        {
            var spidbl = new SPIDBL(
                new ProviderMapper(),
                new BusinessMapper(),
                UserContext,
                new Business.ReadModel.SpidBusinessConfiguration(
                    ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"],
                     ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"],
                    int.Parse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"])
                    )
                );

            this.Steps.Add(new OPCheckData(new OPImportSpidCheckDataRequest()));
            this.Steps.Add(new OPCustomer(spidbl, new OPImportSpidCustomerRequest()));
            this.Steps.Add(new OPOrder(spidbl, new OPImportSpidOrderRequest()));
            this.Steps.Add(new OPUpdateData(spidbl, new OPImportSpidUpdateDataRequest()));

        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            dynamic opActual;
            dynamic opPrev;

            switch (CurrentStepNumber)
            {
                case 1:

                    opActual = operation as OPCheckData;
                    opActual.Parameter.RequestClientIp = Parameter.RequestClientIp;
                    opActual.Parameter.ConventionCode = Parameter.ConventionCode;

                    if (Parameter.Contracts != null)
                        opActual.Parameter.Contracts = CloneContracts();

                    if (Parameter.OptServices != null)
                        opActual.Parameter.OptServices = CloneOTP();

                    if (Parameter.L3Services != null)
                        opActual.Parameter.L3Services = CloneL3();

                    if (Parameter.IdentityService != null)
                        opActual.Parameter.IdentityService = CloneIdentity();

                    if (Parameter.CustomerData != null)
                        opActual.Parameter.CustomerData = CloneDemographicData();

                    break;
                case 2:

                    opActual = operation as OPCustomer;
                    opPrev = previousOperation as OPCheckData;
                    if (opPrev.Result == null || opPrev.Result.Severity > SeverityType.INFO)
                        break;

                    opActual.Parameter.SendMailNewCustomerCredentials = Parameter.SendMailNewCustomerCredentials;
                    opActual.Parameter.UseCustomTemplateForNotifications = Parameter.UseCustomTemplateForNotifications;

                    if (Parameter.CustomerData != null)
                        opActual.Parameter.CustomerData = CloneDemographicData();

                    if (Parameter.Contracts != null)
                        opActual.Parameter.Contracts = CloneContracts();

                    break;
                case 3:

                    opActual = operation as OPOrder;
                    opPrev = previousOperation as OPCustomer;

                    if (opPrev.Result == null || opPrev.Result.Severity > SeverityType.INFO)
                        break;

                    opActual.Parameter.RequestClientIp = Parameter.RequestClientIp;
                    opActual.Parameter.ConventionCode = Parameter.ConventionCode;

                    if (Parameter.Contracts != null)
                        opActual.Parameter.Contracts = CloneContracts();

                    if (Parameter.OptServices != null)
                        opActual.Parameter.OptServices = CloneOTP();

                    if (Parameter.L3Services != null)
                        opActual.Parameter.L3Services = CloneL3();

                    if (Parameter.IdentityService != null)
                        opActual.Parameter.IdentityService = CloneIdentity();

                    if (opPrev.Result.CustomerData != null)
                        opActual.Parameter.CustomerData = CloneCustomerResult(opPrev.Result.CustomerData);

                    break;
                case 4:

                    opActual = operation as OPUpdateData;
                    opPrev = previousOperation as OPOrder;

                    if (opPrev.Result == null || (opPrev.Result.Severity > SeverityType.INFO && !opPrev.Result.OnImportRetrying))
                        break;

                    opActual.Parameter.ConventionCode = Parameter.ConventionCode;

                    if (Parameter.OptServices != null)
                        opActual.Parameter.OptServices = CloneOTP();

                    if (Parameter.L3Services != null)
                        opActual.Parameter.L3Services = CloneL3();

                    if (Parameter.IdentityService != null)
                        opActual.Parameter.IdentityService = CloneIdentity();

                    if (opPrev.Result.OrderID != null)
                        opActual.Parameter.OrderID = opPrev.Result.OrderID;

                    var customerOperation = GetStepOperation<OPCustomer>();
                    if (customerOperation != null
                        && customerOperation.Result != null
                        && customerOperation.Result.CustomerData != null)
                        opActual.Parameter.CustomerID = customerOperation.Result.CustomerData.CustomerCode.ToInt();

                    break;
            }
        }

        public override WFImportSpidServicesResult GetResult()
        {
            var checkResult = GetStepOperation<OPCheckData>().Result;
            var getCustomerResult = GetStepOperation<OPCustomer>().Result;
            var getImportSpidOrderResult = GetStepOperation<OPOrder>().Result;
            var updateDataResult = GetStepOperation<OPUpdateData>().Result;

            var response = new PostImportSpidServiceResponse();

            var builder = new System.Text.StringBuilder();
            SeverityType severity = SeverityType.NONE;

            if (checkResult == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPCheckDataResult is null");
            }
            else if (!checkResult.Severity.Equals(SeverityType.NONE))
            {
                builder.AppendLine("OPCheckData:" + checkResult.Message);
                severity = checkResult.Severity;
            }

            if (getCustomerResult == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPCustomerResult is null");
            }
            else if (!getCustomerResult.Severity.Equals(SeverityType.NONE))
            {
                builder.AppendLine("OPCustomer:" + getCustomerResult.Message);
                severity = getCustomerResult.Severity;
            }
            else
            {
                response.CustomerData = getCustomerResult.CustomerData;
                response.CustomerID = getCustomerResult.CustomerData != null && !string.IsNullOrWhiteSpace(getCustomerResult.CustomerData.CustomerCode)
                                      ? getCustomerResult.CustomerData.CustomerCode.ToInt()
                                      : 0;
                response.NewCustomerCreated = getCustomerResult.NewCustomerCreated;
            }

            if (getImportSpidOrderResult == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPOrderResult is null");
            }
            else if (!getImportSpidOrderResult.Severity.Equals(SeverityType.NONE))
            {
                builder.AppendLine("OPOrder:" + getImportSpidOrderResult.Message);
                if (getImportSpidOrderResult.Severity > severity)
                    severity = getImportSpidOrderResult.Severity;
            }
            else
            {
                response.OrderID = getImportSpidOrderResult.OrderID;
                response.OnImportRetrying = getImportSpidOrderResult.OnImportRetrying;
                response.ComposedKey = string.Format("{0}-{1}", response.CustomerID, getImportSpidOrderResult.ServiceIdentityID); // CustomerID-ServiceID identity
            }

            if (updateDataResult == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPOrderResult is null");
            }
            else if (!updateDataResult.Severity.Equals(SeverityType.NONE))
            {
                builder.AppendLine("OPUpdateData:" + updateDataResult.Message);
                if (updateDataResult.Severity > severity)
                    severity = updateDataResult.Severity;
            }
            else
                response.UpdateServices = updateDataResult.Updated;

            return new WFImportSpidServicesResult
            {
                Severity = severity,
                Success = severity.Equals(SeverityType.NONE) || severity.Equals(SeverityType.INFO),
                Errors = builder.ToString(),
                Result = response
            };

        }

        private IdentityService CloneIdentity()
        {
            return new IdentityService()
            {
                ActivatedDate = Parameter.IdentityService.ActivatedDate,
                DurationYears = Parameter.IdentityService.DurationYears,
                EncryptedIdentityID = Parameter.IdentityService.EncryptedIdentityID,
                ExpiresDate = Parameter.IdentityService.ExpiresDate,
                IdentityID = Parameter.IdentityService.IdentityID,
                IdentityTypeCode = Parameter.IdentityService.IdentityTypeCode,
            };
        }

        private SpidImportDemographicData CloneDemographicData()
        {
            return new SpidImportDemographicData()
            {
                Address = Parameter.CustomerData.Address,
                BirthDay = Parameter.CustomerData.BirthDay.HasValue ? Parameter.CustomerData.BirthDay.Value : new DateTime(1900, 1, 1),
                BusinessName = Parameter.CustomerData.BusinessName,
                CellPhoneNumber = Parameter.CustomerData.CellPhoneNumber,
                City = Parameter.CustomerData.City,
                CoutryCode = Parameter.CustomerData.CoutryCode,
                CustomerType = Parameter.CustomerData.CustomerType,
                Email = Parameter.CustomerData.Email,
                FirstName = Parameter.CustomerData.FirstName,
                FiscalCode = Parameter.CustomerData.FiscalCode,
                LastName = Parameter.CustomerData.LastName,
                PR = Parameter.CustomerData.PR,
                TelNumber = Parameter.CustomerData.TelNumber,
                VATNumber = Parameter.CustomerData.VATNumber,
                ZIPCode = Parameter.CustomerData.ZIPCode,
            };
        }

        private List<SpidOTPServices> CloneOTP()
        {
            List<SpidOTPServices> newList = null;
            if (Parameter.OptServices != null && Parameter.OptServices.Any())
            {
                newList = new List<SpidOTPServices>();
                foreach (var item in Parameter.OptServices)
                {
                    newList.Add(new SpidOTPServices()
                    {
                        ActivatedDate = item.ActivatedDate,
                        ExpireDate = item.ExpireDate,
                        CredentialID = item.CredentialID,
                        DurationYears = item.DurationYears,
                        OTPType = item.OTPType
                    });
                }
            }
            return newList;
        }

        private List<SpidL3Services> CloneL3()
        {
            List<SpidL3Services> newList = null;
            if (Parameter.L3Services != null && Parameter.L3Services.Any())
            {
                newList = new List<SpidL3Services>();
                foreach (var item in Parameter.L3Services)
                {
                    newList.Add(new SpidL3Services()
                    {
                        ActivatedDate = item.ActivatedDate,
                        ExpireDate = item.ExpireDate,
                        CredentialID = item.CredentialID,
                        DurationYears = item.DurationYears,
                        Type = item.Type
                    });
                }
            }
            return newList;
        }

        private List<ContractConsensus> CloneContracts()
        {
            List<ContractConsensus> newList = null;
            if (Parameter.Contracts != null && Parameter.Contracts.Any())
            {
                newList = new List<ContractConsensus>();
                foreach (var item in Parameter.Contracts)
                {
                    newList.Add(new ContractConsensus()
                    {
                        ChannelType = item.ChannelType,
                        Consensus = item.Consensus,
                        ContractId = item.ContractId,
                        ContractTypeCode = item.ContractTypeCode,
                    });
                }
            }
            return newList;
        }

        private Business.ReadModel.CustomerResult CloneCustomerResult(Business.ReadModel.CustomerResult input)
        {
            return new Business.ReadModel.CustomerResult()
            {
                BrandName = input.BrandName,
                CompanyName = input.CompanyName,
                BrandCode = input.BrandCode,
                CompanyCode = input.CompanyCode,
                CustomerCode = input.CustomerCode,
                SubjectLegalTypeID = input.SubjectLegalTypeID,
                CustomerFirstName = input.CustomerFirstName,
                CustomerLastName = input.CustomerLastName,
                CustomerBusinessName = input.CustomerBusinessName,
                UserName = input.UserName,
                CloudUserName = input.CloudUserName,
                FiscalCode = input.FiscalCode,
                VatNumber1 = input.VatNumber1,
                VatNumber2 = input.VatNumber2,
                PhoneNumber = input.PhoneNumber,
                MobilePhoneNumber = input.MobilePhoneNumber,
                FaxNumber = input.FaxNumber,
                Email = input.Email,
                SecondaryEmail = input.SecondaryEmail,
                HasHosting = input.HasHosting,
                HasSignature = input.HasSignature,
                HasTimeStamp = input.HasTimeStamp,
                HasHousing = input.HasHousing,
                HasPrivateCloud = input.HasPrivateCloud,
                HasDefaultPriceList = input.HasDefaultPriceList,
                PriceListCode = input.PriceListCode,
                PriceListName = input.PriceListName,
                StateCode = input.StateCode,
                ProvinceCode = input.ProvinceCode,
                Commune = input.Commune,
                Address = input.Address,
                IsCloudRetailer = input.IsCloudRetailer,
                ZipCode = input.ZipCode,
            };
        }
    }
}