using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public abstract class WFCustomerBase<TValidator> : WorkflowBase<DTO.CustomerInternal, ReadModel.CustomerInfo, TValidator>
        where TValidator : WorkflowOperationValidatorBase<DTO.CustomerInternal>, new()
    {
        public WFCustomerBase(MessageBrokerRequest message) : base(message)
        {
        }


        public virtual void InsertContractSignatures()
        {
            if (Parameter.GdprParameters != null && Parameter.GdprParameters.GdprContractsRequestParameters != null)
            {
                var legl_ModelInterface = new LEGL_ModelInterface(UserContext);
                var legalContractSignatures = legl_ModelInterface.MapGdprContractSignaturesToLegalContractSignatures(Parameter.GdprParameters);

                var request = new InsertContractSignaturesRequest()
                {
                    CustomerCode = Convert.ToInt32(Result.CustomerCode),
                };

                request.SetGDPRContractsConsensusRequest = new SetGDPRContractsConsensusRequest()
                {
                    IPAddress = ClientIP,
                    ServiceCode = Parameter.GdprParameters.GdprContractsRequestParameters.ServiceCode,
                    Details = Parameter
                        .GdprParameters
                        .GdprContractSignatures
                        .Select(c => new GdprContractsConsensusDetail()
                        {
                            Consensus = c.IsSigned,
                            ContractId = c.ContractId,
                            ChannelType = c.ChannelType,
                        }).ToList(),
                    Operator = Result.Usernames == null || !Result.Usernames.Any() ? UserContext.UserName : Result.Usernames[0],
                    ReferenceId = Convert.ToInt32(Result.CustomerCode),
                    ReferenceType = DTO.Enums.GdprContractsConsensusReferenceType.CustomerId,
                };

                legalContractSignatures.ForEach(x => request
                    .LegalContractSignatures
                    .Add(
                        new DTO.LegalContractSignatureInternal
                        {
                            ContractCode = x.ContractCode,
                            CustomerCode = Result.CustomerCode,
                            IsSigned = x.IsSigned,
                            SignatureEmail = Result.ContactData.Email,
                            SignatureIPAddress = ClientIP,
                            SignatureName = Result.ContactData.SubjectLegalTypeID == (int)Aruba.Business.DTO.Enums.SubjectLegalType.Company_Business || Result.ContactData.SubjectLegalTypeID == (int)Aruba.Business.DTO.Enums.SubjectLegalType.IndividualBusiness ?
                                Result.ContactData.BusinessName :
                                string.Format("{0} {1}", Result.ContactData.FirstName, Result.ContactData.LastName),
                            SignedOnUTC = DateTime.UtcNow,
                            Operations = new List<string>() { "Customer.Post" },
                            Language = x.Language,
                            Version = x.Version,
                            IdAnagraficaTechnorail = GetCustomerIdAnagraficaTechnorail(),
                            IdLoginTechnorail = GetCustomerIdLoginTechnorail()
                        }
                    ));

                base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFContract.WFInsertContractSignatures", request);
            }
        }

        public virtual void SendMailGDPR()
        {
            if (Parameter.GdprParameters != null && Parameter.GdprParameters.GdprContractsRequestParameters != null && Parameter.GdprParameters.GdprContractSignatures != null && Parameter.GdprParameters.GdprContractSignatures.Any())
            {
                var email = Parameter.ContactData.Email;
                var postNotificationEvent = new DTO.PostNotificationEvent();

                postNotificationEvent.CompanyCode = "ARUBA";
                postNotificationEvent.BrandCode = "Aruba";
                postNotificationEvent.Username = UserContext.UserName;
                postNotificationEvent.UserID = Result.CustomerCode.ToIntNull() ?? 0;

                postNotificationEvent.NotificationTypeID = (int)DTO.Enums.NotificationType.AccountRegistrationGDPRMail;

                string gdpr_1_code = "T"; //INFORMATIVA
                string gdpr_2_code = "E"; //MAGGIORE ETA
                string gdpr_3_code = "M"; //MARKETING
                string gdpr_4_code = "P"; //PROFILAZIONE

                List<DTO.PostNotificationEventParameter> parameters = new List<DTO.PostNotificationEventParameter>()
                {
                    GetGDPRSignatureParameter(gdpr_1_code),
                    GetGDPRSignatureParameter(gdpr_2_code),
                    GetGDPRSignatureParameter(gdpr_3_code),
                    GetGDPRSignatureParameter(gdpr_4_code)
                };

                parameters.Add(new PostNotificationEventParameter
                {
                    Name = "ANNOCOPYRIGHT",
                    Value = DateTime.Now.Year.ToString()
                });


                parameters.Add(new PostNotificationEventParameter()
                {
                    Name = "COMPANY_SIGNATURE_SECTION",
                    Value = GetCompanySignaturePlaceholder(Parameter.ProvenienceType)
                });


                if (Parameter.GdprParameters.GdprContractSignatures.Any())
                {
                    var ids = Parameter.GdprParameters.GdprContractSignatures.Select(x => x.ContractId);
                    var readModel = new LEGL_ReadModelInterface(UserContext);

                    var contracts = readModel.GetContractInfoByIds(ids.ToArray());

                    if (contracts.Any(x => x.ContractTypeCode == "T"))
                    {
                        var contract = contracts.FirstOrDefault(x => x.ContractTypeCode == "T");
                        parameters.Add(new PostNotificationEventParameter
                        {
                            Name = "LINK",
                            Value = contract.FrontEndUri
                        });
                    }

                    postNotificationEvent.AdditionalAttachAbsoluteFileNames = new List<string>();
                    foreach (var contract in contracts)
                    {
                        if (!string.IsNullOrEmpty(contract.BackEndUri) && !postNotificationEvent.AdditionalAttachAbsoluteFileNames.Any(x => x == contract.BackEndUri))
                        {
                            postNotificationEvent.AdditionalAttachAbsoluteFileNames.Add(contract.BackEndUri);
                        }
                    }
                }
                else
                {
                    parameters.Add(new PostNotificationEventParameter
                    {
                        Name = "LINK",
                        Value = ""
                    });
                }

                postNotificationEvent.NotificationEventParameters = parameters;

                string wF_Assembly = "Aruba.Workflow.ArubaWF";
                string wF_Class = "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent";

                var deliveryData = new List<DTO.PostDeliveryData>();
                deliveryData.Add(new DTO.PostDeliveryData() { ID = Guid.NewGuid(), Recipient = email, ChannelID = 1 });

                postNotificationEvent.DeliveryData = deliveryData;
                base.ExecuteWorkflowAsync<DTO.PostNotificationEvent>(wF_Assembly, wF_Class, postNotificationEvent);
            }
        }

        protected virtual DTO.PostNotificationEventParameter GetGDPRSignatureParameter(string contractCode)
        {
            string contractSigned = "";

            var contract = Parameter.GdprParameters.GdprContractSignatures.FirstOrDefault(x => x.ContractTypeCode == contractCode);

            contractSigned = (contract != null) ? contract.IsSigned.ToString() : null;

            return new DTO.PostNotificationEventParameter
            {
                Name = contractCode,
                Value = contractSigned
            };
        }

        protected virtual string GetBrandNamePlaceholder(int? provenienceType)
        {
            string placeholder = string.Empty;

            switch (provenienceType)
            {
                case (int)DTO.Enums.ProvenienceType.CartCloudIt:
                    placeholder = "Cloud.it";
                    break;
                case (int)DTO.Enums.ProvenienceType.CartCloudFr:
                    placeholder = "ArubaCloud.fr";
                    break;
                case (int)DTO.Enums.ProvenienceType.CartCloudEs:
                    placeholder = "ArubaCloud.es";
                    break;
                case (int)DTO.Enums.ProvenienceType.CartCloudEn:
                    placeholder = "ArubaCloud.com";
                    break;
                case (int)DTO.Enums.ProvenienceType.Cart:
                default:
                    placeholder = "Aruba";
                    break;
            }

            return placeholder;
        }

        protected virtual string GetCompanySignaturePlaceholder(int? provenienceType)
        {
            string placeholder = string.Empty;

            switch (provenienceType)
            {
                case (int)DTO.Enums.ProvenienceType.CartCloudIt:
                    placeholder = "CloudIt";
                    break;
                case (int)DTO.Enums.ProvenienceType.CartCloudFr:
                    placeholder = "CloudFr";
                    break;
                case (int)DTO.Enums.ProvenienceType.CartCloudEs:
                    placeholder = "CloudEs";
                    break;
                case (int)DTO.Enums.ProvenienceType.CartCloudEn:
                    placeholder = "CloudEn";
                    break;
                case (int)DTO.Enums.ProvenienceType.Cart:
                default:
                    placeholder = "Aruba";
                    break;
            }

            return placeholder;
        }

        public abstract int GetCustomerIdLoginTechnorail();

        public abstract int GetCustomerIdAnagraficaTechnorail();
    }
}
