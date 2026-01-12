using Aruba.Business.Infrastructure.Model.DTO.Notification;
using Aruba.Business.Infrastructure.Model.ReadModel.Notification;
using Aruba.Interfaces.Infrastructure.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Operator.Infrastructure.WFNotification.Operations
{
    public class OPCopyDeliveryDataToMongoDB : OperationBase<CopyDeliveryDataToMongoDBParameters, CopyDeliveryDataToMongoDBResult, NullWorkflowOperationValidator<CopyDeliveryDataToMongoDBParameters>>
    {
        public OPCopyDeliveryDataToMongoDB(CopyDeliveryDataToMongoDBParameters parameter) : base(parameter)
        {
        }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Run()
        {
            var model = new NOTIFICATION_ModelInterface(UserContext);
            try
            {
                var page = 1;
                var recordsCopied = 0;
                List<DeliveryDataDetails> deliveryDataFromSnapshot;
                while (true)
                {
                    model.UpdateDeliveryDataSyncOperation(DeliveryDataSyncStatuses.GetData);
                    deliveryDataFromSnapshot = model.GetDeliveryDataSnapshot(page, Parameter.ItemsPerPage);
                    if (!deliveryDataFromSnapshot.Any())
                        break;

                    recordsCopied += deliveryDataFromSnapshot.Count;

                    model.UpdateDeliveryDataSyncOperation(DeliveryDataSyncStatuses.DeleteOldData, recordsCopied, Parameter.TotalItemsInSnapshot);
                    model.DeleteDeliveryDatas(deliveryDataFromSnapshot.Select(d => d.ID));

                    model.UpdateDeliveryDataSyncOperation(DeliveryDataSyncStatuses.WriteData);
                    model.InsertDeliveryDatas(deliveryDataFromSnapshot);

                    model.UpdateDeliveryDataSyncOperation(DeliveryDataSyncStatuses.DeleteSnapshot);
                    model.RemoveDeliveryDataFromSnapshot(page, Parameter.ItemsPerPage);

                    page++;
                }

                model.EndDeliveryDataSync();
                Result = new CopyDeliveryDataToMongoDBResult
                {
                    TotalRowsCopiedToMongoDB = recordsCopied
                };
            }
            catch (Exception ex)
            {
                model.EndDeliveryDataSync(ex);
                throw;
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
