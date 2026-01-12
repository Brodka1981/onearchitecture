using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity.Request;
using Aruba.Business.DTO.ESecurity.Result;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Interfaces.Esecurity;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.Import;
using Aruba.Workflow.ESecurity.Spid.SpidChangeOwnerAndType;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class WFSpidChangeOwnerAndType : WorkflowBase<WFSpidChangeOwnerAndTypeRequest, WFSpidChangeOwnerAndTypeResult, WFSpidChangeOwnerAnTypeValidator>
    {
        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps() { return new ObservableCollection<IOperationBase>(); }


        public WFSpidChangeOwnerAndType(MessageBrokerRequest message) : base(message)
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

            this.Steps.Add(new OPSpidChangeOwnerAndTypeCheckData(new OPSpidChangeOwnerAndTypeCheckDataRequest()));


        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    ((OPSpidChangeOwnerAndTypeCheckData)operation).Parameter.RequestClientIp = Parameter.RequestClientIp;
                    
                    if (Parameter.Contracts != null)
                        ((OPSpidChangeOwnerAndTypeCheckData)operation).Parameter.Contracts = CloneContracts();
                    if (Parameter.NewIdentityService != null)
                        ((OPSpidChangeOwnerAndTypeCheckData)operation).Parameter.NewIdentityService = CloneIdentity();
                    if (Parameter.NewCustomerData != null)
                        ((OPCheckData)operation).Parameter.CustomerData = CloneDemographicData();

                    break;
            }
        }

        public override WFImportSpidServicesResult GetResult()
        {
            return new WFImportSpidServicesResult();
        }

        private IdentityService CloneIdentity()
        {
            return new IdentityService()
            {
                ActivatedDate = Parameter.NewIdentityService.ActivatedDate,
                DurationYears = Parameter.NewIdentityService.DurationYears,
                EncryptedIdentityID = Parameter.NewIdentityService.EncryptedIdentityID,
                ExpiresDate = Parameter.NewIdentityService.ExpiresDate,
                IdentityID = Parameter.NewIdentityService.IdentityID,
                IdentityTypeCode = Parameter.NewIdentityService.IdentityTypeCode,
            };
        }
        private SpidImportDemographicData CloneDemographicData()
        {
            return new SpidImportDemographicData()
            {
                Address = Parameter.NewCustomerData.Address,
                BirthDay = Parameter.NewCustomerData.BirthDay.HasValue ? Parameter.NewCustomerData.BirthDay.Value : new DateTime(1900, 1, 1),
                BusinessName = Parameter.NewCustomerData.BusinessName,
                CellPhoneNumber = Parameter.NewCustomerData.CellPhoneNumber,
                City = Parameter.NewCustomerData.City,
                CoutryCode = Parameter.NewCustomerData.CoutryCode,
                CustomerType = Parameter.NewCustomerData.CustomerType,
                Email = Parameter.NewCustomerData.Email,
                FirstName = Parameter.NewCustomerData.FirstName,
                FiscalCode = Parameter.NewCustomerData.FiscalCode,
                LastName = Parameter.NewCustomerData.LastName,
                PR = Parameter.NewCustomerData.PR,
                TelNumber = Parameter.NewCustomerData.TelNumber,
                VATNumber = Parameter.NewCustomerData.VATNumber,
                ZIPCode = Parameter.NewCustomerData.ZIPCode,
            };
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


    }
}
