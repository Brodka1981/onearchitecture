using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Notifications.Helpers
{
    public class NotificationOperationHelper
    {
        private readonly CONNECTIVITY_ReadModelInterface connectivityReadModelInterface;

        public NotificationOperationHelper(CONNECTIVITY_ReadModelInterface connectivityReadModelInterface)
        {
            this.connectivityReadModelInterface = connectivityReadModelInterface;
        }

        public string GetBuildingAreaCode(string activationBuildingId)
        {
            // later we can completely remove this helper as it's no longer used
            return string.Empty;
        }
    }
}