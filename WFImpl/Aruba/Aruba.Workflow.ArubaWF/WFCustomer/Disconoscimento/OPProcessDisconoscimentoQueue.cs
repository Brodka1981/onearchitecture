using System.Diagnostics.Eventing.Reader;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Aruba.Business.ReadModel;
using System.Net.Http;
using NTF = Aruba.WebApi.Client.Notifications;
using System.Collections.Generic;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPProcessDisconoscimentoQueue : OperationBase<ProcessDisconoscimentoQueueRequest, ProcessDisconoscimentoQueueResponse, NullWorkflowOperationValidator<ProcessDisconoscimentoQueueRequest>>
    {
        public OPProcessDisconoscimentoQueue(ProcessDisconoscimentoQueueRequest parameter) : base(parameter) { }
        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return true; } }

        public override void Run()
        {

            Result = new ProcessDisconoscimentoQueueResponse() { Details = new List<ProcessDisconoscimentoQueueResponseDetail>() };
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var technoCustModelInterface = new TECHNO_CUST_ModelInterface(UserContext);

            var itemsToProcess = technoCustReadModelInterface.GetDisconoscimentoQueueToProcessItems();

            foreach (var itemToProcess in itemsToProcess)
            {
                string error = null;
                bool notificationSent = false;
                bool requestExpired = false;

                try
                {
                    var sendDisconoscimentoNotificationRequest = new SendDisconoscimentoNotificationRequest() { GuidChange = itemToProcess.GuidChange };
                    var response = ExecuteWorkflow<SendDisconoscimentoNotificationRequest>("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFCustomer.WFSendDisconoscimentoNotification", sendDisconoscimentoNotificationRequest, false);
            
                    if (response.Success)
                    {
                        var resultValue = response.GetResultValue<SendDisconoscimentoNotificationResponse>();
                        notificationSent = resultValue.NotificationSent;
                        requestExpired = resultValue.RequestExpired;
                    }
                    else
                    {                       
                        error = response.Error.Message;
                    }

                    if (response.Success || response.Error.MessageCode.Code == MessageCodesCustomer.ERR_DISCONOSCIMENTO_DATA_NOT_FOUND.Code)
                        technoCustModelInterface.RemoveDisconoscimentoQueueItem(itemToProcess.CustomerDisconoscimentoQueueItemId);

                }
                catch (Exception ex)
                {
                    error = ex.Message;
                }
                finally
                {
                    Result.Details.Add(new ProcessDisconoscimentoQueueResponseDetail()
                    {
                        GuidChange = itemToProcess.GuidChange,
                        NotificationSent = notificationSent,
                        RequestExpired = requestExpired,
                        Error = error
                    });
                }

            }

        }

        public override void Reverse()
        {
        }


    }
}