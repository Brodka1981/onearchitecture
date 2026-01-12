using Aruba.Notification.MongoDB.DAL.Contexts;
using Aruba.Notification.MongoDB.DAL.Entities;
using Aruba.Notification.MongoDB.DAL.Extensions;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Notification.MongoDB.DAL
{
    public class ArubaNotificationDAL
    {
        #region Persistent Collections

        private IMongoCollection<DeliveryDataSyncOperation> _deliveryDataSyncOperationCollection;
        private IMongoCollection<DeliveryDataSyncOperation> DeliveryDataSyncOperationCollection
        {
            get
            {
                if (_deliveryDataSyncOperationCollection == null)
                    _deliveryDataSyncOperationCollection = MongoDBContext.Instance.GetDeliveryDataSyncOperationCollection();
                return _deliveryDataSyncOperationCollection;
            }
        }

        private IMongoCollection<DeliveryData> _deliveryDataCollection;
        private IMongoCollection<DeliveryData> DeliveryDataCollection
        {
            get
            {
                if (_deliveryDataCollection == null)
                    _deliveryDataCollection = MongoDBContext.Instance.GetDeliveryDataCollection();
                return _deliveryDataCollection;
            }
        }

        #endregion


        #region DeliveryDataSyncOperation Methods

        public DeliveryDataSyncOperation GetDeliveryDataSyncOperation()
        {
            return DeliveryDataSyncOperationCollection.AsQueryable().SingleOrDefault();
        }

        public DeliveryDataSyncOperation StartNewDeliveryDataSync(DeliveryDataSyncStatuses status = DeliveryDataSyncStatuses.TakeSnapshot)
        {
            var stored = GetDeliveryDataSyncOperation();

            if (stored != null
                && stored.IsRunning
                && stored.UpdateOnUtc.HasValue
                && stored.UpdateOnUtc.Value.AddSeconds(180) >= DateTime.UtcNow)
                throw new Exceptions.SyncAlreadyRunningException("Sync already running");


            int id = 1;
            if (stored != null)
            {
                id = stored.ID + 1;
                stored.LastExecution = null;
                CleanDeliveryDataSyncOperation();
            }

            var result = new DeliveryDataSyncOperation
            {
                ID = id,
                StartOnUtc = DateTime.UtcNow,
                IsRunning = true,
                Status = status,
                LastExecution = stored
            };

            UpdateDeliveryDataSyncOperation(result);

            return result;
        }

        public void UpdateDeliveryDataSyncOperation(DeliveryDataSyncStatuses status, int? current = null, int? total = null)
        {
            var stored = GetDeliveryDataSyncOperation();
            stored.Status = status;
            if (current.HasValue)
                stored.Current = current;
            if (total.HasValue)
                stored.Total = total;
            UpdateDeliveryDataSyncOperation(stored);
        }

        public void EndDeliveryDataSync(Exception error = null)
        {
            var stored = GetDeliveryDataSyncOperation();

            stored.EndOnUtc = DateTime.UtcNow;
            stored.IsRunning = false;
            stored.Error = error;
            stored.Status = error == null ? DeliveryDataSyncStatuses.Ready : DeliveryDataSyncStatuses.Failed;

            UpdateDeliveryDataSyncOperation(stored);
        }

        private void CleanDeliveryDataSyncOperation()
        {
            DeliveryDataSyncOperationCollection.DeleteMany(x => true);
        }

        private void UpdateDeliveryDataSyncOperation(DeliveryDataSyncOperation value)
        {
            value.UpdateOnUtc = DateTime.UtcNow;
            DeliveryDataSyncOperationCollection.ReplaceOne(d => d.ID == value.ID, value, new UpdateOptions { IsUpsert = true });
        }

        #endregion


        #region DeliveryData Methods

        public List<DeliveryDataSummary> GetDeliveryDataSummary(DateTime startDate)
        {
            var aggOpt = new AggregateOptions { AllowDiskUse = true };
            return DeliveryDataCollection.Aggregate(aggOpt)
                .Match(Builders<DeliveryData>.Filter.Gte(d => d.CreatedOnUtc, startDate))
                .Group(d => d.StatusID, g => new DeliveryDataSummary { StatusID = g.Key, Total = g.Count() }).ToList();
        }

        public PagedResult<DeliveryDataBase> GetDeliveryData(int pageNum, int pageSize, string contains = null,
            int? channelId = null, int? statusId = null, int? languageId = null, int? orderId = null, int? serviceId = null,
            int? serviceTypeId = null, DateTime? startDate = null, DateTime? endDate = null,
            string sortBy = null, string sortMode = null)
        {

            var filters = new List<FilterDefinition<DeliveryData>>();


            if (channelId.HasValue)
                filters.Add(Builders<DeliveryData>.Filter.Eq(d => d.ChannelID, channelId.Value));

            if (statusId.HasValue)
                filters.Add(Builders<DeliveryData>.Filter.Eq(d => d.StatusID, statusId.Value));

            if (languageId.HasValue)
                filters.Add(Builders<DeliveryData>.Filter.Eq(d => d.LanguageID, languageId.Value));

            if (orderId.HasValue)
                filters.Add(Builders<DeliveryData>.Filter.Eq(d => d.OrderID, orderId.Value));

            if (serviceId.HasValue)
                filters.Add(Builders<DeliveryData>.Filter.Eq(d => d.ServiceID, serviceId.Value));

            if (serviceTypeId.HasValue)
                filters.Add(Builders<DeliveryData>.Filter.Eq(d => d.ServiceTypeID, serviceTypeId.Value));

            if (startDate.HasValue)
            {
                filters.Add(Builders<DeliveryData>.Filter.Gte(d => d.CreatedOnUtc, startDate.Value));
            }
            if (endDate.HasValue)
            {
                filters.Add(Builders<DeliveryData>.Filter.Lte(d => d.CreatedOnUtc, endDate.Value));
            }

            if (!string.IsNullOrEmpty(contains))
                filters.Add(Builders<DeliveryData>.Filter.AnyEq(d => d.Recipient, contains));


            /* Replace Find with Aggregate; Find exceed memory limit.
             * Aggregation Framework allow disk use for big data */
            var aggOpt = new AggregateOptions { AllowDiskUse = true };
            var aggregate = DeliveryDataCollection.Aggregate(aggOpt).Match(Builders<DeliveryData>.Filter.And(filters));

            /* Count filtered records */
            var resCount = aggregate.Group(d => 0, d => new { count = d.Count() }).SingleOrDefault();
            var count = resCount != null ? resCount.count : 0;


            /* If Count > 0 retrieve data */
            var result = new List<DeliveryDataBase>();
            if (count > 0)
            {
                /* Sort */
                if (!string.IsNullOrWhiteSpace(sortBy) && !string.IsNullOrWhiteSpace(sortMode))
                {
                    if (sortMode.ToUpper() == "ASC")
                        aggregate = aggregate.Sort(Builders<DeliveryData>.Sort.Ascending(sortBy));
                    else
                        aggregate = aggregate.Sort(Builders<DeliveryData>.Sort.Descending(sortBy));
                }

                /* Skip, Limit and Project to DeliveryDataV2Base */
                result = aggregate.Skip((pageNum - 1) * pageSize).Limit(pageSize).Project(d => new DeliveryDataBase
                {
                    ID = d.ID,
                    NotificationEventID = d.NotificationEventID,
                    StatusID = d.StatusID,
                    OrderID = d.OrderID,
                    ServiceID = d.ServiceID,
                    ChannelID = d.ChannelID,
                    Recipient = d.Recipient,
                    Sender = d.Sender,
                    CreatedOnUtc = d.CreatedOnUtc,
                    ModifiedOnUtc = d.ModifiedOnUtc,
                    IsCopy = d.IsCopy,
                    LanguageID = d.LanguageID,
                    Title = d.Title,
                    ServiceTypeID = d.ServiceTypeID
                }).ToList();
            }

            return new PagedResult<DeliveryDataBase>
            {
                PageNum = pageNum,
                PageSize = pageSize,
                TotalItems = count,
                Items = result
            };
        }

        public DeliveryData GetDeliveryDataDetails(Guid id)
        {
            return DeliveryDataCollection.AsQueryable().SingleOrDefault(d => d.ID == id);
        }

        public void DeleteDeliveryDatas(IEnumerable<Guid> ids)
        {
            DeliveryDataCollection.DeleteMany(new FilterDefinitionBuilder<DeliveryData>().In(d => d.ID, ids));
        }

        public void InsertDeliveryDatas(IEnumerable<DeliveryData> values)
        {
            DeliveryDataCollection.InsertMany(values);
        }

        #endregion
    }
}
