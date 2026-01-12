using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using System.Collections.Generic;
using Aruba.Business.Notifications.Model.Enums;

namespace Aruba.Workflow.Notifications.Releases.Operations
{
    public class OPCheckForNewReleases
        : OperationBase<DTO.CheckForNewReleases,
                        RM.WFCheckForNewReleasesResult, 
                        NullWorkflowOperationValidator<DTO.CheckForNewReleases>>
    {
        public OPCheckForNewReleases(DTO.CheckForNewReleases parameter) 
            : base(parameter)
        {
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {            
            Result = new RM.WFCheckForNewReleasesResult
            {
                Success = true,
                Releases = new List<string>()
            };

            var notificationsInterface = new NOTIFICATIONV2_ModelInterface(UserContext);
            var messageBrokerInterface = new MESSAGEBROKER_ReadModelInterface(UserContext);

            var schedulerRecord =
                messageBrokerInterface.GetLastSchedulerExecution(
                    schedulerName: Parameter.SchedulerName,
                    isSuccess: true);

            if (schedulerRecord == null)
                return;

            var newReleases = notificationsInterface.GetReleases(
                currentPage: 1,
                pageSize: Int32.MaxValue,
                contains: null,
                serviceTypeCode: null,
                notificationTypeCode: null,
                statusId: null,
                releasedFrom: schedulerRecord.StartDate.ToUniversalTime(),
                sortBy: null,
                sortMode: null).Items;

            foreach (var release in newReleases)
            {
                Result.Releases.Add(release.ReleaseName);

                OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                    OperatorAreaNotificationsTypes.CheckForNewReleases,
                    new
                    {
                        sessionId = "nosession",
                        release = release.ReleaseName,
                        releaseDate = release.ReleasedOnUtc
                    });
            }
        }
    }
}
