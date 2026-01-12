using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.Spid.Import
{
    public class OPGetSpidSubAccounts : OperationBase<OPGetSpidSubAccountsRequest, OPGetSpidSubAccountsResult, NullWorkflowOperationValidator<OPGetSpidSubAccountsRequest>>
    {
        private readonly ISpidBusinessLayer _spidBl;

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse() { }

        public OPGetSpidSubAccounts(ISpidBusinessLayer spidBl, OPGetSpidSubAccountsRequest parameter) : base(parameter)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPGetSpidSubAccounts", "ISpidBusinessLayer"));
            _spidBl = spidBl;
        }

        public override void Run()
        {
            Result = new OPGetSpidSubAccountsResult()
            {
                Severity = SeverityType.NONE,
                Message = string.Empty,
                StepName = this.GetType().Name,
                StepOrder = this.StepNumber,
                ServicesToDeprecate = new List<int>()
            };

            if (Parameter == null)
            {
                AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(Result.StepName, "Parameter").Message);
                return;
            }

            if (string.IsNullOrWhiteSpace(Parameter.IdentityID))
            {
                AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_SPID_CHECK_IMPORT_ERROR.AddPar(string.Concat("IdentityID null not valid")).Message);
                return;

            }

            if (string.IsNullOrWhiteSpace(Parameter.ConventionCode))
            {
                AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_SPID_CHECK_IMPORT_ERROR.AddPar(string.Concat("ConventionCode null not valid")).Message);
                return;

            }
            try
            {
                var identityToDeprecated = _spidBl.GetSpidIdentityServiceByIdentityId(Parameter.IdentityID);

                if (   _spidBl.IsConversionConvention(Parameter.ConventionCode)
                    && identityToDeprecated != null
                    && identityToDeprecated.Any())
                {
                    foreach (var item in identityToDeprecated)
                    {

                        if (   !string.IsNullOrWhiteSpace(item.SpidIdentityId)
                            && item.SpidIdentityId.Equals(Parameter.IdentityID, StringComparison.InvariantCultureIgnoreCase)
                            && !string.IsNullOrWhiteSpace(item.SpidIdentityTypeCode)
                        )
                        {
                            switch (_spidBl.ToIdentityType(item.SpidIdentityTypeCode))
                            {
                                case SpidIdentityType.SPID_IDENTITY_UNDERAGE:
                                    Result.ServicesToDeprecate.Add(item.ServiceID);
                                break;
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                AddInformation(SeverityType.ERROR, ex, string.Empty);

                if (ex.InnerException != null)
                    AddInformation(SeverityType.ERROR, ex.InnerException, " - WorkflowOperationException InnerException - ");

            }
        }

        private void AddInformation(SeverityType typeSeverity, Exception ex, string extraMessage)
        {
            if (typeSeverity > Result.Severity)
                Result.Severity = typeSeverity;

            var appender = new StringBuilder(Result.Message);

            if (!string.IsNullOrWhiteSpace(extraMessage))
                appender.Append(extraMessage);

            if (ex != null)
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
            }

            Result.Message = appender.ToString();


        }
    }
}
