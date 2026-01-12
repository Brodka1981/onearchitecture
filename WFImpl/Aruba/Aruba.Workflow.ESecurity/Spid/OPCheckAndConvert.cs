using Aruba.Business.DTO;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.DTO.ESecurity.Result;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.OPValidators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPCheckAndConvert : OperationBase<UpdateSpidDataRequest, CheckAndConvertResult, OPCheckAndConvertValidator>
    {
        private readonly ISpidBusinessLayer _spidBl;

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public OPCheckAndConvert(ISpidBusinessLayer spidBl, UpdateSpidDataRequest parameter) : base(parameter)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPCheckAndConvert", "ISpidBusinessLayer"));

            _spidBl = spidBl;
        }

        public override void Reverse() { }

        public override void Run()
        {
            Result = new CheckAndConvertResult();

            if (Parameter != null)
            {
                StringBuilder txt;

                txt = new StringBuilder();

                if (string.IsNullOrWhiteSpace(Parameter.IdentityId))
                    txt.AppendLine(string.Concat("Invalid null field: ", nameof(Parameter.IdentityId)));
                Result.IdentityId = Parameter.IdentityId;

                if (string.IsNullOrWhiteSpace(Parameter.IdentityTypeEnum))
                    txt.AppendLine(string.Concat("Invalid null field: ", nameof(Parameter.IdentityTypeEnum)));

                if (string.IsNullOrWhiteSpace(Parameter.StatusEnum))
                    txt.AppendLine(string.Concat("Invalid null field: ", nameof(Parameter.StatusEnum)));

                if (  !Parameter.ExpirationDateUtc.HasValue 
                    || Parameter.ExpirationDateUtc.Value <= DateTime.MinValue 
                    || Parameter.ExpirationDateUtc.Value >= DateTime.MaxValue)
                    txt.AppendLine(string.Concat("Invalid null field: ", nameof(Parameter.ExpirationDateUtc)));

                if(Parameter.Credentials != null && Parameter.Credentials.Any())
                    foreach (var cred in Parameter.Credentials)
                    {
                        if (string.IsNullOrWhiteSpace(cred.CredentialLevelEnum))
                            txt.AppendLine(string.Concat("Invalid null field: ", nameof(cred.CredentialLevelEnum)));

                        if (string.IsNullOrWhiteSpace(cred.CredentialTypeEnum))
                            txt.AppendLine(string.Concat("Invalid null field: ", nameof(cred.CredentialTypeEnum)));

                        if (string.IsNullOrWhiteSpace(cred.CredentialStatusEnum))
                            txt.AppendLine(string.Concat("Invalid null field: ", nameof(cred.CredentialStatusEnum)));

                        if (  !cred.CredentialExpirationDateUtc.HasValue 
                            || cred.CredentialExpirationDateUtc.Value <= DateTime.MinValue 
                            || cred.CredentialExpirationDateUtc.Value >= DateTime.MaxValue)
                            txt.AppendLine(string.Concat("Invalid field: ", nameof(cred.CredentialExpirationDateUtc)));
                    }

                if (txt.Length.Equals(default(int)))
                {
                    try
                    {
                        Result.Converted = new List<UpdateSpidServiceDataRequest>(_spidBl.CreateRequestToUpdate(Parameter));
                    }
                    catch (Exception ex)
                    {
                        txt.AppendLine(string.Format("Errors on convert '{0}': {1}", Parameter.IdentityId, ex.Message));
                    }
                }

                if (txt.Length.Equals(default(int)))
                    Result.Success = true;
                else
                    Result.Errors = txt.ToString();
            }
        }
    }
}
