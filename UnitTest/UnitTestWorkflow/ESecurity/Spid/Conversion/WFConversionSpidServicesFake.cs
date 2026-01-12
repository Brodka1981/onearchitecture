using System;
using System.Collections.Generic;
using System.Linq;
using Aruba;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;

namespace UnitTestWorkflow.ESecurity.Spid.Conversion
{
    public class WFConversionSpidServicesFake
    {

        public WFPostImportSpidServiceRequest Parameter;
        public OPCheckDataFake checkResult;
        public OPGetSpidSubAccountsFake getSpidSubAccounts;
        public OPCustomerFake getCustomerResult;
        public OPOrderFake getImportSpidOrderResult;
        public OPUpdateDataFake updateDataResult;
        public OPDeleteDeliverySpidServiceFake deleteDeliverySpidService;
        private readonly ISpidBusinessFake _blfake;

        public WFConversionSpidServicesFake(ISpidBusinessFake blfake, WFPostImportSpidServiceRequest parameter)
        {
            Parameter = parameter;
            _blfake = blfake;
        }

        /// <summary>
        /// Simulate Run
        /// </summary>
        public void Run()
        {
            checkResult = new OPCheckDataFake(new OPImportSpidCheckDataRequest()
            {
                RequestClientIp = Parameter.RequestClientIp,
                ConventionCode = Parameter.ConventionCode,
                Contracts = CloneContracts(),
                OptServices = CloneOTP(),
                L3Services = CloneL3(),
                IdentityService = CloneIdentity(),
                CustomerData = CloneDemographicData(),
            });
            checkResult.Run();

            if (checkResult.Result.Severity <= SeverityType.INFO)
            {
                getSpidSubAccounts = new OPGetSpidSubAccountsFake(_blfake, new OPGetSpidSubAccountsRequest()
                {
                    ConventionCode = Parameter.ConventionCode,
                    IdentityID = Parameter.IdentityService.IdentityID
                });
                getSpidSubAccounts.Run();

                if (getSpidSubAccounts.Result.Severity <= SeverityType.INFO)
                {
                    getCustomerResult = new OPCustomerFake(_blfake, new OPImportSpidCustomerRequest()
                    {
                        SendMailNewCustomerCredentials = Parameter.SendMailNewCustomerCredentials,
                        UseCustomTemplateForNotifications = Parameter.UseCustomTemplateForNotifications,
                        CustomerData = CloneDemographicData(),
                        Contracts = CloneContracts()
                    });
                    getCustomerResult.Run();

                    if (getCustomerResult.Result.Severity <= SeverityType.INFO)
                    {

                        getImportSpidOrderResult = new OPOrderFake(_blfake, new OPImportSpidOrderRequest()
                        {
                            RequestClientIp = Parameter.RequestClientIp,
                            ConventionCode = Parameter.ConventionCode,
                            Contracts = CloneContracts(),
                            OptServices = CloneOTP(),
                            L3Services = CloneL3(),
                            IdentityService = CloneIdentity(),
                            CustomerData = CloneCustomerResult(getCustomerResult.Result.CustomerData),
                        });

                        getImportSpidOrderResult.Run();

                        if (getImportSpidOrderResult.Result.Severity <= SeverityType.INFO)
                        {

                            updateDataResult = new OPUpdateDataFake(_blfake, new OPImportSpidUpdateDataRequest()
                            {
                                ConventionCode = Parameter.ConventionCode,
                                CustomerID = getCustomerResult.Result.CustomerData.CustomerCode.ToInt(),
                                OrderID = getImportSpidOrderResult.Result.OrderID,
                                IdentityService = CloneIdentity(),
                                L3Services = CloneL3(),
                                OptServices = CloneOTP(),
                            });

                            updateDataResult.Run();

                            if (updateDataResult.Result.Severity <= SeverityType.INFO)
                            {
                                deleteDeliverySpidService = new OPDeleteDeliverySpidServiceFake(_blfake, new DeleteSpidServiceRequest()
                                {
                                    ListOfServiceID = getSpidSubAccounts.Result.ServicesToDeprecate
                                });

                                deleteDeliverySpidService.Run();
                            }
                        }
                    }
                }
            }
        }

        public WFConversionSpidServicesResult GetResult()
        {
            var response = new ConversionSpidServiceResponse();

            var builder = new System.Text.StringBuilder();
            SeverityType severity = SeverityType.NONE;

            if (checkResult == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPCheckDataResult is null");
            }
            else if (!checkResult.Result.Severity.Equals(SeverityType.NONE))
            {
                builder.AppendLine("OPCheckData:" + checkResult.Result.Message);
                severity = checkResult.Result.Severity;
            }

            if (getSpidSubAccounts == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPGetSpidSubAccounts is null");
            }
            else if (!getSpidSubAccounts.Result.Severity.Equals(SeverityType.NONE))
            {
                builder.AppendLine("OPGetSpidSubAccounts:" + checkResult.Result.Message);
                severity = checkResult.Result.Severity;
            }

            if (getCustomerResult == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPCustomerResult is null");
            }
            else if (!getCustomerResult.Result.Severity.Equals(SeverityType.NONE))
            {
                builder.AppendLine("OPCustomer:" + getCustomerResult.Result.Message);
                severity = getCustomerResult.Result.Severity;
            }
            else
            {
                response.CustomerID = getCustomerResult.Result.CustomerData != null && !string.IsNullOrWhiteSpace(getCustomerResult.Result.CustomerData.CustomerCode)
                                      ? getCustomerResult.Result.CustomerData.CustomerCode
                                      : "0";
                response.NewCustomerCreated = getCustomerResult.Result.NewCustomerCreated;
            }

            if (getImportSpidOrderResult == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPOrderResult is null");
            }
            else if (!getImportSpidOrderResult.Result.Severity.Equals(SeverityType.NONE))
            {
                builder.AppendLine("OPOrder:" + getImportSpidOrderResult.Result.Message);
                if (getImportSpidOrderResult.Result.Severity > severity)
                    severity = getImportSpidOrderResult.Result.Severity;
            }
            else
            {
                response.OrderID = getImportSpidOrderResult.Result.OrderID;
                response.IsRetry = getImportSpidOrderResult.Result.OnImportRetrying;
                response.ComposedKey = string.Format("{0}-{1}", response.CustomerID, getImportSpidOrderResult.Result.ServiceIdentityID); // CustomerID-ServiceID identity
            }

            if (updateDataResult == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPOrderResult is null");
            }
            else if (!updateDataResult.Result.Severity.Equals(SeverityType.NONE))
            {
                builder.AppendLine("OPUpdateData:" + updateDataResult.Result.Message);
                if (updateDataResult.Result.Severity > severity)
                    severity = updateDataResult.Result.Severity;
            }
            else
                response.UpdateServices = updateDataResult.Result.Updated;


            if (deleteDeliverySpidService == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("OPDeleteDeliverySpidService is null");
            }
            else
            {
                if (deleteDeliverySpidService.Result.DeleteDeliveryService == null || !deleteDeliverySpidService.Result.DeleteDeliveryService.Any())
                    builder.AppendLine("OPDeleteDeliverySpidService: no deleted service");
                else
                {
                    response.ServiceDeleted = new List<Aruba.Business.ReadModel.DeleteSpidService>();
                    response.ServiceDeleted.AddRange(deleteDeliverySpidService.Result.DeleteDeliveryService);
                }
            }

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

        private Aruba.Business.ReadModel.CustomerResult CloneCustomerResult(Aruba.Business.ReadModel.CustomerResult input)
        {
            return new Aruba.Business.ReadModel.CustomerResult()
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
