using System;
using System.Linq;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Sync.Operations
{
    public class OPCopyDeliveryDataToMongoDB : OperationBase<
        DTO.CopyDeliveryDataToMongoDBParameters, RM.CopyDataToMongoDBResult, NullWorkflowOperationValidator<DTO.CopyDeliveryDataToMongoDBParameters>>
    {
        public OPCopyDeliveryDataToMongoDB(DTO.CopyDeliveryDataToMongoDBParameters parameter) : base(parameter)
        {
        }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Run()
        {
            var model = new NOTIFICATIONV2_ModelInterface(UserContext);
            model.UpdateDataSyncOperation(RM.DeliveryDataSyncStatuses.PreparingForSync,
                        currentNotificationEvent: 0,
                        currentDeliveryData: 0,
                        totalDeliveryData: Parameter.TotalDeliveryDataInSnapshot,
                        totalNotificationEvents: Parameter.TotalNotificationEventsInSnapshot);

            int totalDeliveryDataCopiedToMongoDB = 0,
                totalNotificationEventsCopiedToMongoDB = 0;
            try
            {
                for(;;)
                {
                    //TODO: Mauro 18-02-2021 verificare mongo
                    model.UpdateDataSyncOperation(status: RM.DeliveryDataSyncStatuses.FetchingNotificationEventFromSQLServer);
                    var notificationEventsFromSnapshot = model.PeekNotificationEventsFromSnapshot(Parameter.NumberOfNotificationEventsToTakePerCycle);
                    if (notificationEventsFromSnapshot == null || !notificationEventsFromSnapshot.Any())
                        break;

                    //Upserting notification events...
                    totalNotificationEventsCopiedToMongoDB += notificationEventsFromSnapshot.Count;
                    model.UpdateDataSyncOperation(status: RM.DeliveryDataSyncStatuses.InsertingNotificationEventInMongoDB,
                        currentNotificationEvent: totalNotificationEventsCopiedToMongoDB);
                    model.UpdateManyNotificationEventsInMongoDB(notificationEventsFromSnapshot);

                    //Upserting delivery data...
                    model.UpdateDataSyncOperation(status: RM.DeliveryDataSyncStatuses.FetchingDeliveryDataFromSQLServer);
                    var deliveryDataFromSnapshot = model.PeekDeliveryDataFromSnapshot(Parameter.NumberOfNotificationEventsToTakePerCycle);
                    totalDeliveryDataCopiedToMongoDB += deliveryDataFromSnapshot.Count;
                    model.UpdateDataSyncOperation(status: RM.DeliveryDataSyncStatuses.UpdatingDeliveryDataInMongoDB,
                               currentDeliveryData: totalDeliveryDataCopiedToMongoDB);
                    model.UpdateManyDeliveryDataInMongoDB(deliveryDataFromSnapshot, notificationEventsFromSnapshot);

                    model.UpdateDataSyncOperation(RM.DeliveryDataSyncStatuses.DeleteSnapshot);
                    model.RemoveDataFromSnapshot(Parameter.NumberOfNotificationEventsToTakePerCycle);
                }

                model.EndDataSync();
                Result = new RM.CopyDataToMongoDBResult
                {
                    TotalDeliveryDataCopiedToMongoDB = totalDeliveryDataCopiedToMongoDB,
                    TotalNotificationEventsCopiedToMongoDB = totalNotificationEventsCopiedToMongoDB
                };
            }
            catch(Exception ex)
            {
                model.EndDataSync(ex);
                throw;
            }
        }
        
        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
