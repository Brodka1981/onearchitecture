using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Aruba.Workflow.Services.AutoRenew;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class OPSmsDisableAutoRenewPF : OperationBase<DTO.SmsDisableAutoRenew, List<SmsAutomaticDisableResult>, NullWorkflowOperationValidator<DTO.SmsDisableAutoRenew>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSmsDisableAutoRenewPF(DTO.SmsDisableAutoRenew parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            Result = new List<SmsAutomaticDisableResult>();
            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
            List<int?> smsAutoRechargeToDisable = readModel.GetPhysicalPersonWithAutoRecharge();
            var locTechnorailDal = new ArubaTechnorailDAL();


            List<SmsAutomaticRenewalInternal> toDeactivate = new List<SmsAutomaticRenewalInternal>();
            foreach (int i in  smsAutoRechargeToDisable)
            {
                var profileResult = locTechnorailDal.ArubaTechnorailContext.USP_SmsCart_GetProfileBasicInfo(i);
                var profile = profileResult.FirstOrDefault();

                SmsAutomaticRenewalInternal smsAutomaticRenewalInternal = new SmsAutomaticRenewalInternal();
                smsAutomaticRenewalInternal.Enable = false;
                smsAutomaticRenewalInternal.AddressIp = "127.0.0.1";
                smsAutomaticRenewalInternal.UserLogin = profile.Login;
                smsAutomaticRenewalInternal.Company = 1;
                smsAutomaticRenewalInternal.ServiceId = i;
                smsAutomaticRenewalInternal.ServiceType = DTO.Enums.ServiceType.SmsTrendoo;

                //base.ExecuteWorkflowAsync("Aruba.Workflow.Sms", "Aruba.Workflow.Sms.WFPutSmsAutomaticRenewal", smsAutomaticRenewalInternal);
                toDeactivate.Add(smsAutomaticRenewalInternal);

            }

            foreach(SmsAutomaticRenewalInternal r in toDeactivate)
            {
                
                OPUpdateSmsAutomaticRenewal oPUpdateSmsAutomaticRenewal = new OPUpdateSmsAutomaticRenewal(r);
                oPUpdateSmsAutomaticRenewal.Run();
                var res = oPUpdateSmsAutomaticRenewal.GetResult< ReadModel.SmsAutomaticRenewalResult>();
                Result.Add(new SmsAutomaticDisableResult { idSMSMobyt = r.ServiceId, IsDeactivationMade = res.IsDeactivationMade, IsSuccess = res.IsSuccess });
            }
            

        }

        public override void Reverse()
        {
        }


    }
}
