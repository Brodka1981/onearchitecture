using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity.Result;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPGetUnpaidOrdersFromDeletedServices : OperationBase<List<int>, UnpaidOrdersDeletedServicesResult, NullWorkflowOperationValidator<List<int>>>
    {
        private readonly ISpidBusinessLayer _spidBl;

        public OPGetUnpaidOrdersFromDeletedServices(ISpidBusinessLayer spidBl, List<int> services) : base(services)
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
                ListElements = null,
            };

            if (Parameter == null || !Parameter.Any())
            {
                Result.Message = new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(this.GetType().Name, nameof(Parameter))).Message;
                Result.Severity = SeverityType.ERROR;
                return;
            }

            Result.ListElements = new List<ServiceOrdersToDeleted>();

            foreach (var serviceID in Parameter)
            {
                var temp = new ServiceOrdersToDeleted()
                {
                    Success = true,
                    ServiceID = serviceID,
                    ErrorMessage = null,
                    OrdersToDelete = new List<int>(),
                };

                try
                {
                    var srv = _spidBl.GetSpidServiceDetail(serviceID);
                    
                    // if exists
                    if (srv == null)
                        temp.ErrorMessage = "Service not found";
                    else if (!_spidBl.ToServiceState(srv.ServiceStatusID).Equals(ServiceStatus.Deleted))
                        temp.ErrorMessage = string.Format("Service is not deleted but in {0}", _spidBl.ToServiceState(srv.ServiceStatusID).ToString());
                    else if (!srv.OTPServiceTypeId.HasValue // isn't otp
                        || !_spidBl.ToSpidOtpType(srv.OTPServiceTypeId.Value).Equals(SpidOtpType.SPID_OTP_MOBILE) // isn't otp mobile
                        )
                    {
                        var unpaidOrderForServiceIDs = _spidBl.GetUnpaidOrderForServiceIDs(new List<int>() { srv.ServiceID });

                        if (   unpaidOrderForServiceIDs != null 
                            && unpaidOrderForServiceIDs.Any() // exists orders
                            && !Result.ListElements.SelectMany(a => a.OrdersToDelete)
                                                  .Where(b => !unpaidOrderForServiceIDs.Distinct().Contains(b))
                                                  .Any() // not already present
                            )
                            temp.OrdersToDelete.AddRange(unpaidOrderForServiceIDs.Distinct().ToList());
                    }
                }
                catch (Exception ex)
                {
                    temp.Success = false;
                    temp.ErrorMessage = ex.Message;
                }

                Result.ListElements.Add(temp);
            }

        }
    }

}
