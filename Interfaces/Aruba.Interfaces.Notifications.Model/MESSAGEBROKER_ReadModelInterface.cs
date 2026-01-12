using Aruba.Interfaces.Common;
using Aruba.Notifications.DAL;
using System.Linq;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Interfaces.Notifications.Model
{
    public class MESSAGEBROKER_ReadModelInterface : NotificationsModelInterfaceBase
    {
        ArubaMessageBrokerReadDAL dalMessageBroker = new ArubaMessageBrokerReadDAL();

        public MESSAGEBROKER_ReadModelInterface(UserContext userContext)
                : base(userContext)
        { }

        public RM.SchedulerExecution GetLastSchedulerExecution(string schedulerName, bool? isSuccess = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalMessageBroker.Context
                    .USP_Notifications_GetLastSchedulerExecution(schedulerName, isSuccess)
                    .Select(u => new RM.SchedulerExecution
                    {
                        ConsoleID = u.ConsoleID,
                        EndDate = u.EndDate,
                        Error = u.Error,
                        IsSuccess = u.IsSuccess,
                        MessageBrokerRequest = u.MessageBrokerRequest,
                        MessageID = u.MessageID,
                        SchedulerExecutionsID = u.SchedulerExecutionsID,
                        SchedulerID = u.SchedulerID,
                        ServerIP = u.ServerIP,
                        StartDate = u.StartDate,
                        WorkflowClassAssembly = u.WorkflowClassAssembly,
                        WorkflowClassName = u.WorkflowClassName,
                        WorkflowResult = u.WorkflowResult
                    })
                    .SingleOrDefault();
            });
        }
    }
}
