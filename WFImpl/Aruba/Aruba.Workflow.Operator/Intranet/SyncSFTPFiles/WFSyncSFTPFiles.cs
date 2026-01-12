using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class WFSyncSFTPFiles : WorkflowBase<DTO.WFSyncSFTPFiles_Request, ReadModel.WFSyncSFTPFiles_Response, NullWorkflowOperationValidator<DTO.WFSyncSFTPFiles_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFSyncSFTPFiles(MessageBrokerRequest message)
            : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSyncSFTPFiles(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }

        public override void ExecuteNextWorkflowAsync()
        {

            if (Result.SyncronizedFiles != null && Result.SyncronizedFiles.Any())
            {
                var recipientMail = ConfigurationManager.AppSettings.Get(string.Format("{0}_SyncNotifyMailRecipient", Parameter.ConfigurationsPrefix));
                var notificationTypeId = ConfigurationManager.AppSettings.Get(string.Format("{0}_SyncNotifyMailNotificationTypeId", Parameter.ConfigurationsPrefix));
                var syncName = ConfigurationManager.AppSettings.Get(string.Format("{0}_SyncName", Parameter.ConfigurationsPrefix));
                var filesDetail = BuildFilesDetail(Result.SyncronizedFiles);

                var parameterNotification = new PostNotificationEvent();
                parameterNotification.CompanyCode = "ARUBA";
                parameterNotification.BrandCode = "ARUBA";
                parameterNotification.NotificationTypeID = notificationTypeId.ToInt();
                parameterNotification.LanguageID = 10;
                parameterNotification.DeliveryData = new List<PostDeliveryData>(){
                    new PostDeliveryData(){
                        ChannelID = 1,
                        Recipient = recipientMail,
                        ID = Guid.NewGuid()
                    }
                };
                parameterNotification.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
                {
                    new DTO.PostNotificationEventParameter() { Name = "FILES_DETAIL", Value = filesDetail },
                    new DTO.PostNotificationEventParameter() { Name = "N_FILES_SYNCRONIZED", Value = Result.SyncronizedFiles.Count().ToString() },
                    new DTO.PostNotificationEventParameter() { Name = "SYNCHRONIZATION_NAME", Value = syncName }
                };
                parameterNotification.Username = UserContext.UserName;
                base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", parameterNotification);
            }

        }

        private string BuildFilesDetail(List<string> files)
        {
            var stringBuilder = new StringBuilder();
            foreach (var file in files)
            {
                stringBuilder.AppendFormat("{0}<br/>", file);
            }
            return stringBuilder.ToString();
        }

    }
}
