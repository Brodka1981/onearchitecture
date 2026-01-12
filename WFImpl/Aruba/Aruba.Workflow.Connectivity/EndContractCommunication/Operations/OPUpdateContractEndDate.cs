using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.EndContractCommunication.Operations
{
    public class OPUpdateContractEndDate : OperationBase<DTO.EndContractCommunicationUpdateContractEndDateParameters, ReadModel.EndContractCommunicationUpdateContractEndDateResponse, NullWorkflowOperationValidator<DTO.EndContractCommunicationUpdateContractEndDateParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public OPUpdateContractEndDate(DTO.EndContractCommunicationUpdateContractEndDateParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface.ReplaceDAL(deliveryModelInterface.GetDAL());
        }

        public override void Run()
        {
            Result = new ReadModel.EndContractCommunicationUpdateContractEndDateResponse();

            try
            {
                var fiberServiceToExtendContractDateList = deliveryReadModelInterface.GetFiberServiceToExtendContract();
                foreach (var fiberServiceToExtendContractDate in fiberServiceToExtendContractDateList)
                {
                    var currentResultDetail = new ReadModel.EndContractCommunicationUpdateContractEndDateResponseDetail();
                    Result.Details.Add(currentResultDetail);
                    Result.Picked++;

                    currentResultDetail.ServiceId = fiberServiceToExtendContractDate.ServiceId;

                    try
                    {
                        deliveryModelInterface.BeginTransaction();

                        if (fiberServiceToExtendContractDate.ContractEndDate.HasValue && fiberServiceToExtendContractDate.ContractDuration > 0)
                        {
                            var renewDate = fiberServiceToExtendContractDate.ContractEndDate.Value.AddMonths(fiberServiceToExtendContractDate.ContractDuration);
                            deliveryModelInterface.SetFiberServiceContractEndDate(fiberServiceToExtendContractDate.ServiceId, renewDate);

                            Result.Processed++;
                        }
                        else if (!fiberServiceToExtendContractDate.ContractEndDate.HasValue)
                        {
                            currentResultDetail.ProcessingErrors.Add("End contract date is null");
                        }
                        else
                        {
                            currentResultDetail.ProcessingErrors.Add("Duration of contract is not valid");
                        }

                        if (currentResultDetail.ProcessingErrors.Count > 0)
                        {
                            Result.InError++;
                        }

                        deliveryModelInterface.CommitTransaction();
                        currentResultDetail.IsProcessed = true;
                    }
                    catch (Exception ex)
                    {
                        deliveryModelInterface.RollbackTransaction();

                        currentResultDetail.ProcessingFail = ex.ToString();
                        Result.Failed++;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ENDCONTRACTCOMMUNICATION_OPUPDATECONTRACTENDDATE, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
