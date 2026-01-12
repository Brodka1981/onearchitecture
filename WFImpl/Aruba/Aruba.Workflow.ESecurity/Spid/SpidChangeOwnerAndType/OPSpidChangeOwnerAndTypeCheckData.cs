using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity.Request;
using Aruba.Business.DTO.ESecurity.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.Spid.SpidChangeOwnerAndType
{
    public class OPSpidChangeOwnerAndTypeCheckData : OperationBase<OPSpidChangeOwnerAndTypeCheckDataRequest, OPSpidChsngeOwnerAndTypeCheckDataResult, NullWorkflowOperationValidator<OPSpidChangeOwnerAndTypeCheckDataRequest>>
    {
        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse() { }

        public OPSpidChangeOwnerAndTypeCheckData(OPSpidChangeOwnerAndTypeCheckDataRequest parameter) : base(parameter) 
        { 
        
        }
        

        public override void Run()
        {
            Result = new OPSpidChangeOwnerAndTypeCheckDataResult()
            {
                Severity = SeverityType.NONE,
                Message = string.Empty,
                StepName = this.GetType().Name,
                StepOrder = this.StepNumber,
                Success = true,
            };

            var appender = new StringBuilder();
            var minDate = new DateTime(1900, 1, 1);

            try
            {

                //Checking CustomerData
                if (Parameter.NewCustomerData == null)
                    appender.AppendLine(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(Result.StepName, "CustomerData").Message);

                //Checking IdentityService
                if (Parameter.NewIdentityService == null)
                    appender.AppendLine(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(Result.StepName, "IdentityService").Message);
                else
                {
                    if (string.IsNullOrWhiteSpace(Parameter.NewIdentityService.IdentityID))
                        appender.AppendLine("IdentityID is null or empty");

                    //Checking EncryptedIdentityID
                    if (string.IsNullOrWhiteSpace(Parameter.NewIdentityService.EncryptedIdentityID))
                        appender.AppendLine("EncriptedIdentityID is null or empty");

                    //Checking Activation date
                    if (Parameter.NewIdentityService.ActivatedDate.HasValue && Parameter.NewIdentityService.ActivatedDate.Value <= minDate)
                        appender.AppendLine(string.Format("Activated date Identity is invalid: {0}", Parameter.NewIdentityService.ActivatedDate));

                    //Checking expire date
                    if (Parameter.NewIdentityService.ExpiresDate < minDate)
                        appender.AppendLine(string.Format("Expire date Identity is invalid: {0}", Parameter.NewIdentityService.ExpiresDate));

                    //Checking duration
                    if (Parameter.NewIdentityService.DurationYears <= 0)
                        appender.AppendLine(string.Format("Duration Identity is invalid: {0}", Parameter.NewIdentityService.DurationYears));
                }

                if (Parameter.Contracts == null)
                    appender.AppendLine(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(Result.StepName, "Contracts").Message);
                else
                {
                    //Checking GDPR contracts - only needed for first order 
                    if (Parameter.Contracts == null)
                        appender.AppendLine("No contracts were found.");
                    else if (Parameter.Contracts.Count < 3)
                        appender.AppendLine("Invalid number of contracts, almost 3 required.");
                }
                                

                if (string.IsNullOrWhiteSpace(Parameter.RequestClientIp)
                    || Parameter.RequestClientIp.Equals("::1")
                    || Parameter.RequestClientIp.Equals("127.0.0.1"))
                    Parameter.RequestClientIp = Helper.GetLocalIPAddress();

            }
            catch (Exception ex)
            {
                if (ex != null)
                {
                    appender.AppendLine("Message: " + ex.Message);
                    appender.AppendLine("StackTrace: " + ex.StackTrace);
                }
            }


            Result.Success = appender.Length.Equals(0);
            Result.Severity = Result.Success ? SeverityType.NONE : SeverityType.WARNING;
            Result.Message = appender.ToString();
        }


    }
}
