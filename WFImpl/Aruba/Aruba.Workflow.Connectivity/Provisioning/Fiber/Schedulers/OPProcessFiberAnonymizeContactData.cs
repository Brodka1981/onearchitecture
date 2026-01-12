using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberAnonymizeContactData : OperationBase<DTO.ProcessFiberAnonymizeContactDataParameters, ReadModel.ProcessFiberAnonymizeContactDataResult, NullWorkflowOperationValidator<DTO.ProcessFiberAnonymizeContactDataParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberAnonymizeContactData(DTO.ProcessFiberAnonymizeContactDataParameters parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            var checkResults = new List<ReadModel.ProcessFiberAnonymizeContactDataDetail>();

            Result = new ReadModel.ProcessFiberAnonymizeContactDataResult { Results = checkResults };

            try
            {
                foreach (var fiberService in GetServiceToProcess())
                {
                    checkResults.Add(Process(fiberService));
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ANONYMIZECONTACTDATASCHEDULE_PROCESSINGFAILURE, ex);
            }

            if (checkResults.Any(result => !result.IsProcessed))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ANONYMIZECONTACTDATASCHEDULE_PROCESSINGINCOMPLETE);
            }
        }

        private List<FiberServicesToAnonymize> GetServiceToProcess()
        {
            var result = deliveryReadModelInterface.GetFiberServicesToAnonymize()
                .Where(fiberService => ContactDataIsAnonymized(fiberService.ContactFirstName, fiberService.ContactLastName, fiberService.ContactPhoneNumber) == false)
                .ToList();

            return result;
        }

        private ReadModel.ProcessFiberAnonymizeContactDataDetail Process(ReadModel.FiberServicesToAnonymize fiberService)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            try
            {
                var isImmediateToAnonymize = (fiberService.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.Deactivated);

                if (isImmediateToAnonymize)
                {
                    AnonymizeFiberContactData(fiberService.ServiceId);
                }
                else
                {
                    FiberOrderInfo serviceInfo = null;

                    try
                    {
                        serviceInfo = technoServReadModelInterface.GetFiberOrderInfo(fiberService.Orderid);
                    }
                    catch { }

                    if (serviceInfo != null && serviceInfo.IsCanceled)
                    {
                        AnonymizeFiberContactData(serviceInfo.ServiceId);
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
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_ANONYMIZECONTACTDATASCHEDULE;
                processingException = ex;
            }

            return new ReadModel.ProcessFiberAnonymizeContactDataDetail
            {
                ServiceId = fiberService.ServiceId,
                IsProcessed = processingErrorCode == null,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
            };
        }

        private void AnonymizeFiberContactData(int serviceId)
        {
            //init transaction
            deliveryModelInterface.BeginTransaction();
            //anonymize fiber service contact data
            deliveryModelInterface.FiberServiceAnonymizeContactData(serviceId);
            //get fiber service user referets
            var historyReferentsData = deliveryReadModelInterface.GetServiceUserReferentHistory(serviceId);
            //anonymize each fiber service user referets
            if (historyReferentsData != null)
            {
                foreach (var historyReferentData in historyReferentsData)
                {
                    deliveryModelInterface.FiberServiceAnonymizeUserReferentHistory(historyReferentData.ID);
                }
            }
            //commit transaction
            deliveryModelInterface.CommitTransaction();
        }

        public override void Reverse()
        {
        }

        private bool ContactDataIsAnonymized(string contactFirstName, string contactLastName, string contactPhoneNumber)
        {
            bool contactFirstNameIsAnonymized = true;
            bool contactLastNameIsAnonymized = true;
            bool contactPhoneNumberIsAnonymized = true;

            //contactFirstName
            if (!string.IsNullOrEmpty(contactFirstName))
            {
                contactFirstName = contactFirstName.Trim();

                if (contactFirstName.Length > 3)
                {
                    contactFirstNameIsAnonymized = contactFirstName.Substring(0, contactFirstName.Length - 3).Replace("*", string.Empty) == string.Empty;
                }

                if (contactFirstName.Length == 3)
                {
                    contactFirstNameIsAnonymized = contactFirstName.Substring(1, 2) == "**";
                }

                if (contactFirstName.Length == 2)
                {
                    contactFirstNameIsAnonymized = contactFirstName.Substring(1, 1) == "*";
                }
            }

            //contactLastName
            if (!string.IsNullOrEmpty(contactLastName))
            {
                contactLastName = contactLastName.Trim();

                if (contactLastName.Length > 3)
                {
                    contactLastNameIsAnonymized = contactLastName.Substring(0, contactLastName.Length - 3).Replace("*", string.Empty) == string.Empty;
                }

                if (contactLastName.Length == 3)
                {
                    contactLastNameIsAnonymized = contactLastName.Substring(1, 2) == "**";
                }

                if (contactLastName.Length == 2)
                {
                    contactLastNameIsAnonymized = contactLastName.Substring(1, 1) == "*";
                }
            }

            //contactPhoneNumber
            if (!string.IsNullOrEmpty(contactPhoneNumber) && contactPhoneNumber.Length > 3)
            {
                contactPhoneNumber = contactPhoneNumber.Trim();

                contactPhoneNumberIsAnonymized = contactPhoneNumber.Substring(0, contactPhoneNumber.Length - 3).Replace("*", string.Empty) == string.Empty;
            }

            return contactFirstNameIsAnonymized && contactLastNameIsAnonymized && contactPhoneNumberIsAnonymized;
        }
    }
}