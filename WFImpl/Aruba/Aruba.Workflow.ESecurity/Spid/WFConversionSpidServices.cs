using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Interfaces.Esecurity;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.Import;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class WFConversionSpidServices : WorkflowBase<WFPostImportSpidServiceRequest, WFConversionSpidServicesResult, WFConversionSpidServicesValidator>
    {
        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps() { return new ObservableCollection<IOperationBase>(); }

        public WFConversionSpidServices(MessageBrokerRequest message) : base(message)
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
            this.Steps.Add(new OPGetSpidSubAccounts(spidbl, new OPGetSpidSubAccountsRequest()));
            this.Steps.Add(new OPCustomer(spidbl, new OPImportSpidCustomerRequest()));
            this.Steps.Add(new OPOrder(spidbl, new OPImportSpidOrderRequest()));
            this.Steps.Add(new OPUpdateData(spidbl, new OPImportSpidUpdateDataRequest()));
            this.Steps.Add(new OPDeleteDeliverySpidService(spidbl, new DeleteSpidServiceRequest()));
            //this.Steps.Add(new OPGetUnpaidOrdersFromDeletedServices(spidbl, new List<int>()));
            //this.Steps.Add(new WFOrder.OPCancelUnpaidOrder(new CustAreaOderRequest()));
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
                    opPrev = previousOperation as OPCheckData;
                    if (opPrev.Result == null || opPrev.Result.Severity > SeverityType.INFO)
                        break;

                    opActual = operation as OPGetSpidSubAccounts;
                    opActual.Parameter.ConventionCode = Parameter.ConventionCode;
                    opActual.Parameter.IdentityID = Parameter.IdentityService == null ? string.Empty : Parameter.IdentityService.IdentityID;
                    break;
                case 3:

                    var opCheckData = GetStepOperation<OPCheckData>();
                    if (opCheckData == null || opCheckData.Result == null || opCheckData.Result.Severity > SeverityType.INFO)
                        break;

                    opActual = operation as OPCustomer;
                    opActual.Parameter.SendMailNewCustomerCredentials = Parameter.SendMailNewCustomerCredentials;
                    opActual.Parameter.UseCustomTemplateForNotifications = Parameter.UseCustomTemplateForNotifications;

                    if (Parameter.CustomerData != null)
                        opActual.Parameter.CustomerData = CloneDemographicData();

                    if (Parameter.Contracts != null)
                        opActual.Parameter.Contracts = CloneContracts();

                    break;
                case 4:
                    opPrev = previousOperation as OPCustomer;
                    if (opPrev.Result == null || opPrev.Result.Severity > SeverityType.INFO)
                        break;

                    opActual = operation as OPOrder;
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
                case 5:
                    opPrev = previousOperation as OPOrder;
                    if (opPrev.Result == null || (opPrev.Result.Severity > SeverityType.INFO && !opPrev.Result.OnImportRetrying))
                        break;

                    opActual = operation as OPUpdateData;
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

                case 6:
                    opPrev = previousOperation as OPUpdateData;
                    if (opPrev.Result == null || opPrev.Result.Severity > SeverityType.INFO)
                        break;

                    opActual = operation as OPDeleteDeliverySpidService;
                    var opGetSpidSubAccounts = GetStepOperation<OPGetSpidSubAccounts>();

                    if (opGetSpidSubAccounts != null
                        && opGetSpidSubAccounts.Result != null
                        && opGetSpidSubAccounts.Result.Severity <= SeverityType.INFO)
                    {
                        opActual.Parameter.ListOfServiceID = new List<int>();
                        opActual.Parameter.ListOfServiceID.AddRange(opGetSpidSubAccounts.Result.ServicesToDeprecate);
                    }

                    break;
                //case 7:

                //    var deletedServices = previousOperation as OPDeleteDeliverySpidService;

                //    if (deletedServices != null
                //      || deletedServices.Result != null
                //      || deletedServices.Result.DeleteDeliveryService != null
                //      || deletedServices.Result.DeleteDeliveryService.Any(a => a.Success)
                //      )
                //    {
                //        opActual = operation as OPGetUnpaidOrdersFromDeletedServices;
                //        opActual.Parameter = new List<int>(deletedServices.Result.DeleteDeliveryService
                //                                              .Where(b => b.Success)
                //                                              .Select(c => c.ServiceID)
                //                                              .Distinct());
                //    }
                //    break;
                //case 8:

                //    var unpaidOrders = previousOperation as OPGetUnpaidOrdersFromDeletedServices;
                //    if (unpaidOrders == null
                //      || unpaidOrders.Result == null
                //      || unpaidOrders.Result.Severity <= SeverityType.NONE
                //      || unpaidOrders.Result.ListElements == null
                //      || unpaidOrders.Result.ListElements.Any(a => a.Success)
                //      )
                //    {

                //        opActual = operation as WFOrder.OPCancelUnpaidOrder;
                //        opActual.Parameter = new List<int>(unpaidOrders.Result.ListElements
                //                                              .Where(b => b.Success)
                //                                              .Select(c => c.ServiceID)
                //                                              .Distinct());
                //    }
                //    break;

            }
        }

        public override WFConversionSpidServicesResult GetResult()
        {
            var response = new ConversionSpidServiceResponse();

            var builder = new System.Text.StringBuilder();
            var severity = SeverityType.NONE;

            var checkResult = GetStepOperation<OPCheckData>().Result;
            if (checkResult == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPCheckDataResult is null");
            }
            else if (checkResult.Severity > SeverityType.WARNING)
            {
                builder.AppendLine(string.Concat("OPCheckData error:", checkResult.Message));
                if (checkResult.Severity > severity)
                    severity = checkResult.Severity;
            }

            var getSpidSubAccounts = GetStepOperation<OPGetSpidSubAccounts>().Result;
            if (getSpidSubAccounts == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPGetSpidSubAccounts is null");
            }
            else if (getSpidSubAccounts.Severity > SeverityType.WARNING)
            {
                builder.AppendLine(string.Concat("OPGetSpidSubAccounts error: ", checkResult.Message));
                if (getSpidSubAccounts.Severity > severity)
                    severity = getSpidSubAccounts.Severity;
            }
            else if (getSpidSubAccounts.ServicesToDeprecate == null || !getSpidSubAccounts.ServicesToDeprecate.Any())
                builder.AppendLine(string.Format("OPGetSpidSubAccounts no services to deprecate"));
            else
                builder.AppendLine(string.Format("OPGetSpidSubAccounts services to deprecate : {0}", string.Join(";", getSpidSubAccounts.ServicesToDeprecate.Distinct())));


            var getCustomerResult = GetStepOperation<OPCustomer>().Result;
            if (getCustomerResult == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPCustomerResult is null");
            }
            else if (getCustomerResult.Severity > SeverityType.WARNING)
            {
                builder.AppendLine(string.Concat("OPCustomer error: ", getCustomerResult.Message));
                if (getCustomerResult.Severity > severity)
                    severity = getCustomerResult.Severity;
            }
            else
            {
                response.CustomerID = getCustomerResult.CustomerData != null && !string.IsNullOrWhiteSpace(getCustomerResult.CustomerData.CustomerCode)
                                      ? getCustomerResult.CustomerData.CustomerCode
                                      : "0";
                response.NewCustomerCreated = getCustomerResult.NewCustomerCreated;
            }

            var getImportSpidOrderResult = GetStepOperation<OPOrder>().Result;
            if (getImportSpidOrderResult == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPOrderResult is null");
            }
            else if (getImportSpidOrderResult.Severity > SeverityType.WARNING)
            {
                builder.AppendLine(string.Concat("OPOrder error:", getImportSpidOrderResult.Message));
                if (getImportSpidOrderResult.Severity > severity)
                    severity = getImportSpidOrderResult.Severity;
            }
            else
            {
                response.OrderID = getImportSpidOrderResult.OrderID;
                response.IsRetry = getImportSpidOrderResult.OnImportRetrying;
                response.ComposedKey = string.Format("{0}-{1}", response.CustomerID, getImportSpidOrderResult.ServiceIdentityID); // CustomerID-ServiceID identity
            }

            var updateDataResult = GetStepOperation<OPUpdateData>().Result;
            if (updateDataResult == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPOrderResult is null");
            }
            else if (updateDataResult.Severity > SeverityType.WARNING)
            {
                builder.AppendLine(string.Concat("OPUpdateData error:", updateDataResult.Message));
                if (updateDataResult.Severity > severity)
                    severity = updateDataResult.Severity;
            }
            else
                response.UpdateServices = updateDataResult.Updated;

            var deleteDeliverySpidService = GetStepOperation<OPDeleteDeliverySpidService>().Result;
            if (deleteDeliverySpidService == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPDeleteDeliverySpidService is null");
            }
            else if (deleteDeliverySpidService.DeleteDeliveryService == null || !deleteDeliverySpidService.DeleteDeliveryService.Any())
                builder.AppendLine("OPDeleteDeliverySpidService: no deleted service");
            else
            {
                builder.AppendLine("OPDeleteDeliverySpidService deleted service:");
                deleteDeliverySpidService.DeleteDeliveryService.ForEach(item =>
                {
                    builder.AppendLine(string.Format("ServiceID: {0} - Success: {1} - Error: {2}", item.ServiceID, item.Success, item.Exception));
                });
                response.ServiceDeleted = new List<Business.ReadModel.DeleteSpidService>();
                response.ServiceDeleted.AddRange(deleteDeliverySpidService.DeleteDeliveryService);
            }


            //var unpaidOrders = GetStepOperation<OPGetUnpaidOrdersFromDeletedServices>().Result;
            //if (unpaidOrders == null)
            //{
            //    severity = SeverityType.ERROR;
            //    builder.AppendLine("OPGetUnpaidOrdersFromDeletedServices is null");
            //}
            //else if (unpaidOrders.Severity > SeverityType.WARNING)
            //{
            //    builder.AppendLine(string.Concat("OPGetUnpaidOrdersFromDeletedServices error:", unpaidOrders.Message));
            //    if (unpaidOrders.Severity > severity)
            //        severity = unpaidOrders.Severity;
            //}
            //else if (unpaidOrders.ListElements == null || !unpaidOrders.ListElements.Any())
            //    builder.AppendLine("OPGetUnpaidOrdersFromDeletedServices: no orders to delete");
            //else
            //{
            //    builder.AppendLine("OPGetUnpaidOrdersFromDeletedServices orders to delete: ");
            //    unpaidOrders.ListElements.Select(m => string.Format("{0} : Success: {1} - Orders: {2}", m.ServiceID, m.Success, string.Join(";", m.OrdersToDelete.Distinct())))
            //        .ToList()
            //        .ForEach(h => builder.AppendLine(h));
            //}

            //var cancelUnpaidOrders = GetStepOperation<WFOrder.OPCancelUnpaidOrder>().Result;
            //if (cancelUnpaidOrders == null || !cancelUnpaidOrders.Any())
            //{
            //    severity = SeverityType.ERROR;
            //    builder.AppendLine("OPCancelUnpaidOrder is null");
            //}
            //else
            //{
            //    builder.AppendLine("OPCancelUnpaidOrder orders deleted: ");
            //    cancelUnpaidOrders.Select(m => string.Format("{0} : Success: {1} - ErrorMessage: {2}", m.OrderId, m.Succeeded, m.ErrorMessage))
            //        .ToList()
            //        .ForEach(h => builder.AppendLine(h));
            //}

            return new WFConversionSpidServicesResult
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
                BirthDay = Parameter.CustomerData.BirthDay ?? new DateTime(1900, 1, 1),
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
