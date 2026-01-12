using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity.Result;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPGetUnpaidOrdersDeletedServicesByAnagraphicID : OperationBase<int, UnpaidOrdersDeletedServicesResult, NullWorkflowOperationValidator<int>>
    {
        private readonly ISpidBusinessLayer _spidBl;

        public OPGetUnpaidOrdersDeletedServicesByAnagraphicID(ISpidBusinessLayer spidBl, int anagraphicID) : base(anagraphicID)
        {
            _spidBl = spidBl;
        }

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public override void Reverse() { }

        public override void Run()
        {
            Result = new UnpaidOrdersDeletedServicesResult()
            {
                Severity = SeverityType.NONE,
                Message = string.Empty,
                StepName = this.GetType().Name,
                StepOrder = this.StepNumber,
                ListOrdersToDelete = new List<int>(),
            };

            if (Parameter <= default(int))
            {
                Result.Message = new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(this.GetType().Name, nameof(Parameter))).Message;
                Result.Severity = SeverityType.ERROR;
                return;
            }

            var allServices = _spidBl.GetSpidServiceFromCustomerId(Parameter);

            // no services found
            if (allServices == null || !allServices.Exists(a => a.IdServiceState.HasValue && a.IdServiceState.Value.Equals((int)ServiceStatus.Deleted)))
            {
                Result.Message = "No services found to check unpaid orders";
                Result.Severity = SeverityType.INFO;
                return;
            }

            var listServiceToUse = _spidBl.GetUnpaidOrderForServiceIDs(
                    allServices.Where(a => a.IdServiceState.HasValue && a.IdServiceState.Value.Equals((int)ServiceStatus.Deleted)).Select(s => s.ServiceID).Distinct().ToList()
                    );

            if (listServiceToUse != null && listServiceToUse.Any())
                Result.ListOrdersToDelete.AddRange(listServiceToUse.Distinct().ToList());


        }
    }

}
