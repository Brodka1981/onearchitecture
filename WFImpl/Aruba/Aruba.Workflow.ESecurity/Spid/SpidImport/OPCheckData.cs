using System;
using System.Linq;
using System.Text;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;

namespace Aruba.Workflow.ESecurity.Spid.Import
{
    public class OPCheckData : OperationBase<OPImportSpidCheckDataRequest, OPimportSpidCheckDataResult, NullWorkflowOperationValidator<OPImportSpidCheckDataRequest>>
    {
        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse() { }

        public OPCheckData(OPImportSpidCheckDataRequest parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new OPimportSpidCheckDataResult()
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
                if (Parameter.CustomerData == null)
                    appender.AppendLine(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(Result.StepName, "CustomerData").Message);

                //Checking IdentityService
                if (Parameter.IdentityService == null)
                    appender.AppendLine(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(Result.StepName, "IdentityService").Message);
                else
                {
                    if (string.IsNullOrWhiteSpace(Parameter.IdentityService.IdentityID))
                        appender.AppendLine("IdentityID is null or empty");

                    //Checking EncryptedIdentityID
                    if (string.IsNullOrWhiteSpace(Parameter.IdentityService.EncryptedIdentityID))
                        appender.AppendLine("EncriptedIdentityID is null or empty");

                    //Checking Activation date
                    if (Parameter.IdentityService.ActivatedDate.HasValue && Parameter.IdentityService.ActivatedDate.Value <= minDate)
                        appender.AppendLine(string.Format("Activated date Identity is invalid: {0}", Parameter.IdentityService.ActivatedDate));

                    //Checking expire date
                    if (Parameter.IdentityService.ExpiresDate < minDate)
                        appender.AppendLine(string.Format("Expire date Identity is invalid: {0}", Parameter.IdentityService.ExpiresDate));

                    //Checking duration
                    if (Parameter.IdentityService.DurationYears <= 0)
                        appender.AppendLine(string.Format("Duration Identity is invalid: {0}", Parameter.IdentityService.DurationYears));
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

                if (Parameter.OptServices == null || !Parameter.OptServices.Any())
                    appender.AppendLine(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(Result.StepName, "OptServices").Message);
                else
                    foreach (var itm in Parameter.OptServices)
                    {
                        //Checking CredentialID
                        if (string.IsNullOrWhiteSpace(itm.CredentialID))
                            appender.AppendLine("Credential OTP is null or empty");

                        //Checking ActivatedDate
                        if (itm.ActivatedDate.HasValue && itm.ActivatedDate.Value <= minDate)
                            appender.AppendLine(string.Format("Activated date OTP {1} is invalid for the Credential: {0}", itm.CredentialID, itm.ActivatedDate));

                        //Checking expire date
                        if (itm.ExpireDate < minDate)
                            appender.AppendLine(string.Format("Expire date OTP {1} is invalid for the Credential: {0}", itm.CredentialID, itm.ExpireDate));

                        //Checking duration
                        if (itm.DurationYears <= 0)
                            appender.AppendLine(string.Format("Duration OTP {1} invalid for the Credential: {0}", itm.CredentialID, itm.DurationYears));
                    }

                if (Parameter.L3Services != null && Parameter.L3Services.Any())
                {
                    foreach (var itm in Parameter.L3Services)
                    {
                        //Checking CredentialID
                        if (string.IsNullOrWhiteSpace(itm.CredentialID))
                            appender.AppendLine("Credential OTP is null or empty");

                        //Checking ActivatedDate
                        if (itm.ActivatedDate.HasValue && itm.ActivatedDate.Value <= minDate)
                            appender.AppendLine(string.Format("Activated date OTP {1} is invalid for the Credential: {0}", itm.CredentialID, itm.ActivatedDate));

                        //Checking expire date
                        if (itm.ExpireDate < minDate)
                            appender.AppendLine(string.Format("Expire date OTP {1} is invalid for the Credential: {0}", itm.CredentialID, itm.ExpireDate));

                        //Checking duration
                        if (itm.DurationYears <= 0)
                            appender.AppendLine(string.Format("Duration OTP {1} invalid for the Credential: {0}", itm.CredentialID, itm.DurationYears));
                    }
                }

                if (string.IsNullOrWhiteSpace(Parameter.RequestClientIp)
                    || Parameter.RequestClientIp.Equals("::1", StringComparison.InvariantCultureIgnoreCase)
                    || Parameter.RequestClientIp.Equals("127.0.0.1", StringComparison.InvariantCultureIgnoreCase))
                    Parameter.RequestClientIp = Helper.GetLocalIPAddress();

            }
            catch (Exception ex)
            {
                if (ex.Message != null && !string.IsNullOrWhiteSpace(ex.Message))
                {
                    appender.Append(" Message: ");
                    appender.Append(ex.Message);
                }
                if (ex.StackTrace != null && !string.IsNullOrWhiteSpace(ex.StackTrace))
                {
                    appender.Append(" StackTrace: ");
                    appender.Append(ex.StackTrace);
                }

                if (ex.InnerException != null)
                {
                    if (!string.IsNullOrWhiteSpace(ex.InnerException.Message))
                    {
                        appender.Append(" InnerException Message: ");
                        appender.Append(ex.InnerException.Message);
                    }

                    if (!string.IsNullOrWhiteSpace(ex.InnerException.StackTrace))
                    {
                        appender.Append(" InnerException StackTrace: ");
                        appender.Append(ex.InnerException.StackTrace);
                    }
                }


            }


            Result.Success = appender.Length.Equals(0);
            Result.Severity = Result.Success ? SeverityType.NONE : SeverityType.WARNING;
            Result.Message = appender.ToString();

        }
    }
}
