using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Linq;
using Aruba.Workflow.Cloud.Common;
using System.Collections.Generic;

namespace Aruba.Workflow.Cloud
{
    public class OPPrepareCloudAutoRecharge : OperationBase<DTO.MakeCloudAutoRechargeParameter, DTO.CloudOrder, NullWorkflowOperationValidator<DTO.MakeCloudAutoRechargeParameter>>
    {                
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPrepareCloudAutoRecharge(DTO.MakeCloudAutoRechargeParameter parameter) : base(parameter) { }

        public override void Run()
        {
            var technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var cloudComputing = technoCloudReadModelInterface.GetCloudComputingByServiceID(Parameter.CloudComputingId);
            var customerInfo = technoCustreadModelInterface.GetAnagraficaByLoginId(cloudComputing.IDLogin);
            decimal rechargeCredit = cloudComputing.CreditToAutoRecharge.Value; 
            var loginInfo = technoCustreadModelInterface.GetLoginByLoginId(cloudComputing.IDLogin);
            Result = new DTO.CloudOrder()
            {
                CustomerID = customerInfo.IDAnagrafica,
                RechargeCredit = rechargeCredit,
                UserType = Business.DTO.Enums.CloudComputingUserType.User,
                SendMail = Parameter.SendMail ?? false,
                RechargeCreditProductCode = "CLDRICCRED",
                CloudCompanyID = cloudComputing.CompanyID,
                CloudParentCompanyID = cloudComputing.ParentCompanyId,
                Login = loginInfo.Login
            };
        }
        public override void Reverse()
        {

        }
        
    }
}
