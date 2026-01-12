using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity.Result;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPGetUnpaidOrdersDeletedServices : OperationBase<List<int>, UnpaidOrdersDeletedServicesResult, NullWorkflowOperationValidator<List<int>>>
    {
        private readonly ISpidBusinessLayer _spidBl;

        public OPGetUnpaidOrdersDeletedServices(ISpidBusinessLayer spidBl, List<int> services) : base(services)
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

            if (Parameter == null || !Parameter.Any())
            {
                Result.Message = new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(this.GetType().Name, nameof(Parameter))).Message;
                Result.Severity = SeverityType.ERROR;
                return;
            }

            var listServiceToUse = new List<int>();

            foreach (var serviceID in Parameter)
            {
                var srv = _spidBl.GetSpidServiceDetail(serviceID);

                // if exists
                if (srv != null && srv.ServiceStatusID.Equals((int)ServiceStatus.Deleted))
                {
                    listServiceToUse.Add(serviceID);
                    //check if is identity
                    if (!string.IsNullOrWhiteSpace(srv.SpidID))
                    {
                        var subaccounts = _spidBl.GetSpidServiceAndSubaccountFromCustomerId(srv.CustomerID, true).ToList();

                        // no services found
                        if (subaccounts != null
                            && !subaccounts.Exists(a => !string.IsNullOrWhiteSpace(a.SpidSubAccountParentIdentityId)
                                                     && a.SpidSubAccountParentIdentityId.Equals(srv.SpidID))
                        )
                            listServiceToUse.AddRange(subaccounts.Where(a => !string.IsNullOrWhiteSpace(a.SpidSubAccountParentIdentityId)
                                                                          && a.SpidSubAccountParentIdentityId.Equals(srv.SpidID)
                                                                        )
                                                                 .Select(e => e.ServiceID)
                                                                 .Distinct()
                                                                 .ToList()
                                                      );

                    }
                }
                else
                    Result.Message = string.Format("{0}\r\nServiceID: {1} not found ", Result.Message, serviceID);

            }  

            if (listServiceToUse.Any())
            {
                var unpaidOrderForServiceIDs = _spidBl.GetUnpaidOrderForServiceIDs(listServiceToUse.Distinct().ToList());

                if (unpaidOrderForServiceIDs != null && unpaidOrderForServiceIDs.Any())
                    Result.ListOrdersToDelete.AddRange(unpaidOrderForServiceIDs.Distinct().ToList());
            }

        }
    }
    
}
