using Aruba.Business.Infrastructure.Model.ReadModel.Notification;
using Aruba.Infrastructure.DAL;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Infrastructure.Model.Extensions;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;

namespace Aruba.Interfaces.Infrastructure.Model
{
    public class NOTIFICATION_ModelInterface : NOTIFICATION_ReadModelInterface
    {
        private readonly ArubaNotificationFullDAL dal;
        public NOTIFICATION_ModelInterface(UserContext userContext) : base(userContext)
        {
            dal = new ArubaNotificationFullDAL();
            base.SetDal(dal);
        }

        public void UpdateTemplate(int notificationId, int languageId, int channelId, string templateTitle, 
            string templateContent, string templateContentParams, string modifiedBy)
        {
            RemapInfrastructureSqlException(() =>
            {
                dal.Context.USP_Infrastructure_PutTemplate(notificationId, languageId, channelId, templateTitle, 
                    templateContent, templateContentParams, modifiedBy);
            });
        }

        public int TakeDeliveryDataSnapshot(int timeOutForFailedDataInMinutes)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                dal.Context.USP_Infrastructure_TakeDeliveryDataSnapshot(timeOutForFailedDataInMinutes, totRec);

                return (int)totRec.Value;
            });
        }

        public void RemoveDeliveryDataFromSnapshot(int currentPage, int pageSize)
        {
            RemapInfrastructureSqlException(() =>
            {
                dal.Context.USP_Infrastructure_RemoveDeliveryDataFromSnapshot(currentPage, pageSize);
            });
        }

        #region MongoDB Methods
        public DeliveryDataSyncOperation StartNewDeliveryDataSync(DeliveryDataSyncStatuses status = DeliveryDataSyncStatuses.TakeSnapshot)
        {
            return MongoDAL.StartNewDeliveryDataSync(status.ToMongoEntity()).Parse();
        }

        public void UpdateDeliveryDataSyncOperation(DeliveryDataSyncStatuses status, int? current = null, int? total = null)
        {
            MongoDAL.UpdateDeliveryDataSyncOperation(status.ToMongoEntity(), current, total);
        }

        public void EndDeliveryDataSync(Exception error = null)
        {
            MongoDAL.EndDeliveryDataSync(error);
        }

        public void DeleteDeliveryDatas(IEnumerable<Guid> ids)
        {
            MongoDAL.DeleteDeliveryDatas(ids);
        }

        public void InsertDeliveryDatas(IEnumerable<DeliveryDataDetails> values)
        {
            var entities = values.Select(d => d.ToMongoEntity());
            MongoDAL.InsertDeliveryDatas(entities);
        }
        #endregion
    }
}
