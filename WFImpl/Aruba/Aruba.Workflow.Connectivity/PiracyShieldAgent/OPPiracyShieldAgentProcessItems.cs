using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.Connectivity
{
    public class OPPiracyShieldAgentProcessItems : OperationBase<DTO.PiracyShieldAgentProcessItemsRequest, ReadModel.PiracyShieldAgentProcessItemsResult, NullWorkflowOperationValidator<DTO.PiracyShieldAgentProcessItemsRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPPiracyShieldAgentProcessItems(DTO.PiracyShieldAgentProcessItemsRequest parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private PiracyShieldAgentHelper piracyShieldAgentHelper;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            piracyShieldAgentHelper = new PiracyShieldAgentHelper(deliveryReadModelInterface, deliveryModelInterface);

            Result = new ReadModel.PiracyShieldAgentProcessItemsResult
            {
                Details = new List<ReadModel.PiracyShieldAgentProcessItemDetail>()
            };

            try
            {
                var values = Parameter.Values.Split(',');
                var processingStatus = Parameter.ProcessingStatus;
                Result.ToProcess = values.Length;

                foreach (var value in values)
                {
                    Process(value, processingStatus);
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_PROCESSINGFAILURE, ex);
            }
        }

        private void Process(string value, PiracyShieldAgentProcessingStatuses processingStatuses)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            try
            {
                var item = deliveryReadModelInterface.GetPSAItem(value);
                var canProcessItem = item.PSAProcessingStatus != PiracyShieldAgentProcessingStatuses.Processing;
                var itemAlredyProcessed = item.PSAProcessingStatus == processingStatuses;

                if (!itemAlredyProcessed)
                {
                    if (canProcessItem)
                    {
                        deliveryModelInterface.SetPSAProcessingStartDate(value, DateTime.Now);
                        deliveryModelInterface.SetPSAItemStatus(value, PiracyShieldAgentProcessingStatuses.Processing);

                        if (processingStatuses == PiracyShieldAgentProcessingStatuses.Processed)
                        {
                            SetItemProcessedOnAgicom(value);
                        }

                        deliveryModelInterface.SetPSAItemStatus(value, processingStatuses);
                        deliveryModelInterface.SetPSAProcessingEndDate(value, DateTime.Now);
                    }
                    else
                    {
                        deliveryModelInterface.SetPSAItemErrorDescription(value, MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_UNPROCESSEDALREDYBLOCKED.Message);
                        processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_UNPROCESSEDALREDYBLOCKED;
                    }
                }
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_PROCESSINGFAILURE;
                processingException = ex;
            }
            finally
            {
                try
                {
                    deliveryModelInterface.SetPSAProcessingEndDate(value, DateTime.Now);
                }
                catch (Exception)
                {
                }
            }

            bool isProcessed = processingErrorCode == null;
            if (isProcessed)
            {
                Result.Processed++;
            }
            else
            {
                try
                {
                    deliveryModelInterface.SetPSAItemErrorDescription(value, processingErrorCode?.Message);
                    deliveryModelInterface.SetPSAItemStatus(value, PiracyShieldAgentProcessingStatuses.Pending);
                }
                catch { }

                Result.Failed++;
            }

            Result.Details.Add(new ReadModel.PiracyShieldAgentProcessItemDetail
            {
                Value = value,
                IsProcessed = isProcessed,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
            });
        }

        private void SetItemProcessedOnAgicom(string value)
        {
            //set processing status on agcom
            var result = piracyShieldAgentHelper.SetItemProcessed(value);

            if (result?.Status != "success")
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_SETITEMONAGICOM.AddPar(value, result.ErrorMessage));
            }
        }

        public override void Reverse()
        {
        }
    }
}