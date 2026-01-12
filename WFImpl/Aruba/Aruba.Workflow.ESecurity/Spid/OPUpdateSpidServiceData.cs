using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.OPValidators;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPUpdateSpidServiceData : OperationBase<IList<UpdateSpidServiceDataRequest>, OPUpdateSpidServiceDataResult, OPUpdateSpidServiceValidator>
    {
        private readonly ISpidBusinessLayer _spidbl;

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public override void Reverse() { }

        public OPUpdateSpidServiceData(ISpidBusinessLayer spidbl, IList<UpdateSpidServiceDataRequest> parameter) : base(parameter)
        {
            if (spidbl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(this.GetType().Name, "ISpidBusinessLayer"));
            _spidbl = spidbl;
        }

        public override void Run()
        {
            Result = new OPUpdateSpidServiceDataResult()
            {
                Severity = SeverityType.NONE,
                Message = string.Empty,
                StepName = this.GetType().Name,
                StepOrder = this.StepNumber,
                Response = new List<UpdateSpidServiceDataResponse>()
            };

            if (!Parameter.Any())
            {
                AddInformation(SeverityType.INFO, "No data to update");
                return;
            }

            _spidbl.BeginDeliveryModelTran();

            var results = new List<UpdateSpidServiceDataResponse>();

            try
            {
                if (Parameter != null && Parameter.Any())
                {
                    foreach (var spidService in Parameter)
                    {
                        var temp = new UpdateSpidServiceDataResponse()
                        {
                            Success = false,
                            ErrorMessage = null,
                            ServiceId = spidService.ServiceId,
                            CredentialId = spidService.CredentialId,
                            LevelType = spidService.LevelType,
                            NewExpirationDateUtc = spidService.NewExpirationDateUtc,
                            NewStatusId = spidService.NewStatusId
                        };

                        if (!spidService.ServiceId.HasValue
                            && !spidService.LevelType.HasValue
                            && !string.IsNullOrWhiteSpace(spidService.CredentialId)
                            )
                        {
                            temp.ErrorMessage = "not enough informations to retrieve service to update";
                        }
                        else if (!spidService.NewExpirationDateUtc.HasValue
                              && !spidService.NewStatusId.HasValue)
                        {
                            temp.ErrorMessage = "no values to update";
                        }
                        else
                        {
                            _spidbl.UpdateSpidService(new UpdateSpidService()
                            {
                                ServiceId = spidService.ServiceId,
                                CredentialId = spidService.CredentialId,
                                LevelType = spidService.LevelType,
                                ExpirationDateUtc = spidService.NewExpirationDateUtc,
                                Status = spidService.NewStatusId,
                            });

                            temp.Success = true;
                        }

                        results.Add(temp);
                    }
                }
                _spidbl.CommitDeliveryModelTran();
            }
            catch (Exception ex)
            {
                AddInformation(SeverityType.ERROR, "Message: ", ex.Message, "StackTrace: ", ex.StackTrace);
                _spidbl.RollBackDeliveryModelTran();
            }

            Result.Response.AddRange(results);
        }

        private void AddInformation(SeverityType typeSeverity, params object[] par)
        {
            var appender = new System.Text.StringBuilder(Result.Message);

            foreach (object item in par)
                appender.AppendLine(item.ToString());

            if (typeSeverity > Result.Severity)
                Result.Severity = typeSeverity;

            Result.Message = appender.ToString();
        }
    }
}
