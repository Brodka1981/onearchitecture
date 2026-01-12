using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using DTO = Aruba.Business.DTO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using Enums = Aruba.Business.ReadModel.Enums;
using CC = Aruba.WebApi.Operator.Controllers.CommercialContract;

namespace Aruba.Workflow.Operator.CommercialContract
{
    public class SAPHelpers : CC.SAPHelpers
    {
        /*public bool test()
         {
             bool result = false;
             var readModelInterface = new TECHNO_COMM_ReadModelInterface(null);
             var temp = readModelInterface.GetCommercialContractEvasionData()
             return result;
         }*/
        public bool IsNegotiationInProgressExpired(CommContractsSAPContractsCloudComputingData contract,DateTime? DateRef = null)
        {
            return IsNegotiationInProgressExpired(contract.Contr_NegotiationInProgress.GetValueOrDefault(false), contract.ContractExpirationDate, DateRef);
        }
        public bool IsNegotiationInProgressExpired(Business.ReadModel.CommercialContract contract, DateTime? DateRef=null)
        {
            return IsNegotiationInProgressExpired(contract.NegotiationInProgress, contract.ContractExpirationDate, DateRef);
            
        }
        public bool IsNegotiationInProgressExpired(bool negotiationInProgress, DateTime? contractExpirationDate, DateTime? DateRef = null)
        {
            bool isNegotiationInProgressExpired = false;
            DateTime DateToCheck = (DateTime)DateRef.GetValueOrDefault(DateTime.Now).Date;
            isNegotiationInProgressExpired = (negotiationInProgress && contractExpirationDate.HasValue && contractExpirationDate.Value <= DateToCheck);
            return isNegotiationInProgressExpired;
        }
        public bool IsAutorenewExpired(Business.ReadModel.CommercialContract contract,bool checkNegotiationInProgress, DateTime? DateRef = null)
        {
            bool IsAutorenewExpired = false;
            if (checkNegotiationInProgress && contract.NegotiationInProgress)
                return IsAutorenewExpired;

            DateTime DateToCheck = (DateTime)DateRef.GetValueOrDefault(DateTime.Now).Date;
            IsAutorenewExpired = (!contract.IsAutoRenew.GetValueOrDefault(false) && contract.ContractExpirationDate.HasValue && contract.ContractExpirationDate.Value <= DateToCheck);

            return IsAutorenewExpired;
        }
        public bool IsContractPicked(string contractCode=null, int? contractId=null)
        {
            bool IsContractPicked = false;

            var readModelInterface = new TECHNO_COMM_ReadModelInterface(null);
            IsContractPicked = readModelInterface.IsCommercialContractPicked(contractId, contractCode);
                

                return IsContractPicked;
        }
    }
}
