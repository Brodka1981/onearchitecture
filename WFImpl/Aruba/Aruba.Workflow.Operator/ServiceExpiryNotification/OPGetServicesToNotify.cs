using Aruba.Business.Infrastructure.Model.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPGetServicesToNotify : OperationBase<DTO.ExpiryWindowWorkflowInfo, ReadModel.GetServiceToNotifyOutput, NullWorkflowOperationValidator<DTO.ExpiryWindowWorkflowInfo>>
    {
        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        private readonly DELIVERY_ReadModelInterface _deliveryReadModelInterface;

        public OPGetServicesToNotify(Business.DTO.ExpiryWindowWorkflowInfo parameter) : base(parameter)
        {
            _technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            _deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public override void Run()
        {
            List<ReadModel.ServiceToNotify> servicesForWindow = new List<ReadModel.ServiceToNotify>();
            var result = new ReadModel.GetServiceToNotifyOutput();

            try { 
                if ((DataSourceType)Parameter.ServiceDataSourceType == DataSourceType.StoredProc) { 
                    servicesForWindow = CallStoredProcedureForServices(Parameter.ServiceDataSourceIdentifier, Parameter.Threshold, Parameter.Duration.HasValue ? Parameter.Duration.Value : 1);
                } else
                {
                    //Here you need to call the webservice
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesServiceExpiry.ERR_SERVICEEXPIRY_GET_SERVICES, e);
            }
            //I find the right stored procedure to call

            //I need to filter out the services that have already been sent to NotificationV2 in this window and for this expiry date
            // 1. I search for the Window in ServiceExpiryNotificationHistory
            int? windowHistoryId = _deliveryReadModelInterface.GetExpiryNotificationWindowHistoryID(Parameter.ChannelType, Parameter.ProductCode, Parameter.WindowID);

            if (windowHistoryId.HasValue && windowHistoryId.Value != -1)
            {
                // 2. Given the history Id, I can now query ServiceExpiryNotificationHistoryDetail and apply the filter
                // If no notificationHistoryId is found (windows has never been executed), no filtering is done
                try {
                    servicesForWindow = _deliveryReadModelInterface.FilterAlreadySentNotifications(windowHistoryId.Value, servicesForWindow);
                }
                catch(Exception e)
                {
                    throw new WorkflowOperationException(MessageCodesServiceExpiry.ERR_SERVICEEXPIRY_GET_SERVICESHISTORY, e);
                }
            }

            result.ServicesToNotify = servicesForWindow;

            Result = result;
        }

        private List<ReadModel.ServiceToNotify> CallStoredProcedureForServices(string storedProcedure, int threshold, int duration)
        {
            //StoredProcedure is in format: [DatabaseName].[Schema].[StoredProcedure]
            string[] storedParts = storedProcedure.Split('.');
            if (storedParts.Length != 3)
            {
                throw new Exception("Error in stored procedure name for getting services to notify");
            }

            string databaseName = storedParts[0].Replace("]", "").Replace("[", "");
            string storedProcedureName = storedParts[2].Replace("]", "").Replace("[","");

            switch (databaseName.ToLower())
            {
                case "technorail":
                default:
                    return _technorailReadModelInterface.GetServicesForWindow(storedProcedureName, threshold, duration);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
