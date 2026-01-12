using Aruba.Notification.MongoDB.DAL.Contexts;
using Aruba.Notification.MongoDB.DAL.Entities;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Notification.MongoDB.DAL
{
    public class ArubaNotificationV2DAL
    {
        #region Persistent Collections

        private IMongoCollection<DataSyncOperationV2> _dataSyncOperationCollection;
        private IMongoCollection<DataSyncOperationV2> DataSyncOperationCollection
        {
            get
            {
                if (_dataSyncOperationCollection == null)
                    _dataSyncOperationCollection = MongoDBV2Context.Instance.GetDataSyncOperationCollection();
                return _dataSyncOperationCollection;
            }
        }

        private IMongoCollection<Entities.DeliveryDataV2> _deliveryDataCollection;
        private IMongoCollection<Entities.DeliveryDataV2> DeliveryDataCollection
        {
            get
            {
                if (_deliveryDataCollection == null)
                    _deliveryDataCollection = MongoDBV2Context.Instance.GetDeliveryDataV2Collection();
                return _deliveryDataCollection;
            }
        }

        private IMongoCollection<Entities.NotificationEvent> _notificationEventCollection;
        private IMongoCollection<Entities.NotificationEvent> NotificationEventCollection
        {
            get
            {
                if (_notificationEventCollection == null)
                    _notificationEventCollection = MongoDBV2Context.Instance.GetNotificationEventCollection();
                return _notificationEventCollection;
            }
        }

        #endregion

        #region DataSyncOperation Methods

        public DataSyncOperationV2 GetDataSyncOperation()
        {
            return DataSyncOperationCollection.AsQueryable().SingleOrDefault();
        }

        public DataSyncOperationV2 StartNewDataSync(DataSyncStatusesV2 status = DataSyncStatusesV2.TakeSnapshot)
        {
            var stored = GetDataSyncOperation();

            if (stored != null
                && stored.IsRunning
                && stored.UpdateOnUtc.HasValue
                && stored.UpdateOnUtc.Value.AddMinutes(11) >= DateTime.UtcNow)
                throw new Exceptions.SyncAlreadyRunningException("Sync already running");


            int id = 1;
            if (stored != null)
            {
                id = stored.ID + 1;
                stored.LastExecution = null;
                CleanDataSyncOperation();
            }

            var result = new DataSyncOperationV2
            {
                ID = id,
                StartOnUtc = DateTime.UtcNow,
                IsRunning = true,
                IsFailed = false,
                Status = status,
                LastExecution = stored
            };

            UpdateDataSyncOperation(result);

            return result;
        }

        public void UpdateDataSyncOperation(DataSyncStatusesV2 status, int? currentNotificationEvent = null, int? currentDeliveryData = null,
            int? totalNotificationEvents = null, int? totalDeliveryData = null)
        {
            var stored = GetDataSyncOperation();
            stored.Status = status;
            if (currentDeliveryData != null)
                stored.CurrentDeliveryData = currentDeliveryData;
            if (currentNotificationEvent != null)
                stored.CurrentNotificationEvent = currentNotificationEvent;
            if (totalDeliveryData != null)
                stored.TotalDeliveryData = totalDeliveryData;
            if (totalNotificationEvents != null)
                stored.TotalNotificationEvents = totalNotificationEvents;

            UpdateDataSyncOperation(stored);

        }

        public void EndDataSync(Exception error = null)
        {
            var stored = GetDataSyncOperation();

            stored.EndOnUtc = DateTime.UtcNow;
            stored.IsRunning = false;

            if (error == null)
                stored.Status = DataSyncStatusesV2.Ready;
            else
            {
                stored.IsFailed = true;
                stored.Error = error.ToString();
            }

            UpdateDataSyncOperation(stored);
        }

        private void CleanDataSyncOperation()
        {
            DataSyncOperationCollection.DeleteMany(x => true);
        }

        private void UpdateDataSyncOperation(DataSyncOperationV2 value)
        {
            value.UpdateOnUtc = DateTime.UtcNow;
            DataSyncOperationCollection.ReplaceOne(d => d.ID == value.ID, value, new UpdateOptions { IsUpsert = true });
        }

        #endregion

        #region DeliveryData Methods

        public List<DeliveryDataSummary> GetDeliveryDataSummary(DateTime startDate)
        {
            var aggOpt = new AggregateOptions { AllowDiskUse = true };
            return DeliveryDataCollection.Aggregate(aggOpt)
                .Match(Builders<DeliveryDataV2>.Filter.Gte(d => d.CreatedOnUtc, startDate))
                .Group(d => d.StatusID, g => new DeliveryDataSummary { StatusID = g.Key, Total = g.Count() }).ToList();
        }

        public List<DeliveryDataV2Base> GetDeliveryDataByReferenceID(int pageSize, string sortMode, long? referenceID = null, List<string> serviceTypeCodes = null, string recipient = null,
            string serviceTypeCode = null, string notificationTypeCode = null, int? customerId = null, int? companyId = null,
            int? channelId = null, int? statusId = null, int? languageId = null, string orderId = null, int? serviceId = null,
            string contractCode = null, string uniqueContextCode = null, DateTime? startDate = null, DateTime? endDate = null)
        {

            var filters = new List<FilterDefinition<DeliveryDataV2>>();

            if (serviceTypeCodes != null && serviceTypeCodes.Any())
                filters.Add(Builders<DeliveryDataV2>.Filter.In(d => d.ServiceTypeCode, serviceTypeCodes));

            if (!string.IsNullOrWhiteSpace(serviceTypeCode))
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.ServiceTypeCode, serviceTypeCode));

            if (!string.IsNullOrWhiteSpace(notificationTypeCode))
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.NotificationTypeCode, notificationTypeCode));

            if (channelId.HasValue)
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.ChannelID, channelId.Value));

            if (statusId.HasValue)
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.StatusID, statusId.Value));

            if (languageId.HasValue)
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.LanguageID, languageId.Value));

            if (!string.IsNullOrWhiteSpace(orderId))
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.OrderID, orderId));

            if (serviceId.HasValue)
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.ServiceID, serviceId.Value));

            if (customerId.HasValue)
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.CustomerID, customerId.Value));

            if (companyId.HasValue)
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.CompanyID, companyId.Value));

            if (!string.IsNullOrEmpty(recipient))
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.Recipient, recipient));

            if (!string.IsNullOrEmpty(contractCode))
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.ContractCode, contractCode));

            if (!string.IsNullOrEmpty(uniqueContextCode))
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.UniqueContextCode, uniqueContextCode));


            if (startDate.HasValue)
                filters.Add(Builders<DeliveryDataV2>.Filter.Gte(d => d.CreatedOnUtc, startDate.Value));

            if (endDate.HasValue)
            {
                filters.Add(
                    Builders<DeliveryDataV2>.Filter.Or(
                        Builders<DeliveryDataV2>.Filter.And(
                            Builders<DeliveryDataV2>.Filter.Eq(d => d.ModifiedOnUtc, null),
                            Builders<DeliveryDataV2>.Filter.Lte(d => d.CreatedOnUtc, endDate.Value)
                            ),
                        Builders<DeliveryDataV2>.Filter.Lte(d => d.ModifiedOnUtc, endDate.Value)
                    )
                );
            }


            if (referenceID.HasValue)
            {
                if (sortMode.ToUpper() == "ASC")
                    filters.Add(Builders<DeliveryDataV2>.Filter.Gt(d => d.DeliveryDataID, referenceID.Value));
                else
                    filters.Add(Builders<DeliveryDataV2>.Filter.Lt(d => d.DeliveryDataID, referenceID.Value));
            }

            IFindFluent<DeliveryDataV2, DeliveryDataV2> aggregate = null;
            if (filters.Count > 0)
            {
                aggregate = DeliveryDataCollection.Find(Builders<DeliveryDataV2>.Filter.And(filters));
            }
            else
            {
                aggregate = DeliveryDataCollection.Find(Builders<DeliveryDataV2>.Filter.Empty);
            }
            //var aggregate = DeliveryDataCollection.Find(Builders<DeliveryDataV2>.Filter.And(filters));

            /* Sort */
            if (sortMode.ToUpper() == "ASC")
                aggregate = aggregate.Sort(Builders<DeliveryDataV2>.Sort.Ascending(d => d.DeliveryDataID));
            else
                aggregate = aggregate.Sort(Builders<DeliveryDataV2>.Sort.Descending(d => d.DeliveryDataID));

            /* Skip, Limit and Project to DeliveryDataV2Base */
            var result = aggregate.Limit(pageSize).Project(d => new DeliveryDataV2Base
            {
                DeliveryDataID = d.DeliveryDataID,
                V1_DeliveryDataID = d.V1_DeliveryDataID,
                Attachments = d.Attachments,
                ChannelID = d.ChannelID,
                CompanyID = d.CompanyID,
                CreatedOnUtc = d.CreatedOnUtc,
                CustomerID = d.CustomerID,
                FormatID = d.FormatID,
                LanguageID = d.LanguageID,
                MaxRetries = d.MaxRetries,
                ModifiedOnUtc = d.ModifiedOnUtc,
                NotificationEventID = d.NotificationEventID,
                NotificationTypeCode = d.NotificationTypeCode,
                OrderID = d.OrderID,
                ParentMessageID = d.ParentMessageID,
                Priority = d.Priority,
                QueueID = d.QueueID,
                Recipient = d.Recipient,
                Retries = d.Retries,
                Sender = d.Sender,
                ServiceID = d.ServiceID,
                ServiceTypeCode = d.ServiceTypeCode,
                StatusID = d.StatusID,
                CreatedBy = d.CreatedBy,
                ModifiedBy = d.ModifiedBy,
                TemplatedTitle = d.TemplatedTitle,
                ContractCode = d.ContractCode,
                UniqueContextCode = d.UniqueContextCode,
                CertificationTypeID = d.CertificationTypeID,
                LanguageIsoCode = d.LanguageIsoCode,
                Error = d.Error,
                ReplyTo = d.ReplyTo
            }).ToList();

            return result;
        }

        public PagedResult<DeliveryDataV2Base> GetDeliveryData(int pageNum, int pageSize, List<string> serviceTypeCodes = null, string recipient = null,
            string serviceTypeCode = null, string notificationTypeCode = null, int? customerId = null, int? companyId = null,
            int? channelId = null, int? statusId = null, int? languageId = null, string orderId = null, int? serviceId = null,
            string contractCode = null, string uniqueContextCode = null, DateTime? startDate = null, DateTime? endDate = null,
            string sortBy = null, string sortMode = null)
        {

            var filters = new List<FilterDefinition<DeliveryDataV2>>();

            if (serviceTypeCodes != null && serviceTypeCodes.Any())
                filters.Add(Builders<DeliveryDataV2>.Filter.In(d => d.ServiceTypeCode, serviceTypeCodes));

            if (!string.IsNullOrWhiteSpace(serviceTypeCode))
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.ServiceTypeCode, serviceTypeCode));

            if (!string.IsNullOrWhiteSpace(notificationTypeCode))
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.NotificationTypeCode, notificationTypeCode));

            if (channelId.HasValue)
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.ChannelID, channelId.Value));

            if (statusId.HasValue)
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.StatusID, statusId.Value));

            if (languageId.HasValue)
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.LanguageID, languageId.Value));

            if (!string.IsNullOrWhiteSpace(orderId))
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.OrderID, orderId));

            if (serviceId.HasValue)
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.ServiceID, serviceId.Value));

            if (customerId.HasValue)
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.CustomerID, customerId.Value));

            if (companyId.HasValue)
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.CompanyID, companyId.Value));

            if (!string.IsNullOrEmpty(recipient))
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.Recipient, recipient));

            if (!string.IsNullOrEmpty(contractCode))
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.ContractCode, contractCode));

            if (!string.IsNullOrEmpty(uniqueContextCode))
                filters.Add(Builders<DeliveryDataV2>.Filter.Eq(d => d.UniqueContextCode, uniqueContextCode));

            FilterDefinition<DeliveryDataV2> start = null;
            FilterDefinition<DeliveryDataV2> end = null;

            if (startDate.HasValue)
            {
                start = Builders<DeliveryDataV2>.Filter.Or(
                    Builders<DeliveryDataV2>.Filter.Gte(d => d.CreatedOnUtc, startDate.Value),
                    Builders<DeliveryDataV2>.Filter.Gte(d => d.ModifiedOnUtc, startDate.Value)
                );
            }

            if (endDate.HasValue)
            {
                end = Builders<DeliveryDataV2>.Filter.Or(
                    Builders<DeliveryDataV2>.Filter.Lte(d => d.CreatedOnUtc, endDate.Value),
                    Builders<DeliveryDataV2>.Filter.Lte(d => d.ModifiedOnUtc, endDate.Value)
                );
            }

            if (start != null && end != null)
                filters.Add(Builders<DeliveryDataV2>.Filter.And(start, end));
            else if (start != null)
                filters.Add(start);
            else if (end != null)
                filters.Add(end);


            //if (!string.IsNullOrEmpty(contains))
            //{

            //    filters.Add(Builders<DeliveryDataV2>.Filter.Or(new List<FilterDefinition<DeliveryDataV2>> {
            //        Builders<DeliveryDataV2>.Filter.Eq(d => d.Recipient, contains),
            //        Builders<DeliveryDataV2>.Filter.Eq(d => d.Sender, contains)
            //        })
            //    );

            //    //Text Search, use text index
            //    //filters.Add(Builders<DeliveryDataV2>.Filter.Text(contains));
            //}



            /* Replace Find with Aggregate; Find exceed memory limit.
             * Aggregation Framework allow disk use for big data */
            var aggOpt = new AggregateOptions { AllowDiskUse = true };
            var aggregate = DeliveryDataCollection.Aggregate(aggOpt);
            if (filters.Count > 0)
            {
                aggregate = aggregate.Match(Builders<DeliveryDataV2>.Filter.And(filters));
            }

            /* Count filtered records */
            var resCount = aggregate.Group(d => 0, d => new { count = d.Count() }).SingleOrDefault();
            var count = resCount != null ? resCount.count : 0;


            /* If Count > 0 retrieve data */
            var result = new List<DeliveryDataV2Base>();
            if (count > 0)
            {
                /* Sort */
                if (!string.IsNullOrWhiteSpace(sortBy) && !string.IsNullOrWhiteSpace(sortMode))
                {
                    if (sortMode.ToUpper() == "ASC")
                        aggregate = aggregate.Sort(Builders<DeliveryDataV2>.Sort.Ascending(sortBy));
                    else
                        aggregate = aggregate.Sort(Builders<DeliveryDataV2>.Sort.Descending(sortBy));
                }

                /* Skip, Limit and Project to DeliveryDataV2Base */
                result = aggregate.Skip((pageNum - 1) * pageSize).Limit(pageSize).Project(d => new DeliveryDataV2Base
                {
                    DeliveryDataID = d.DeliveryDataID,
                    V1_DeliveryDataID = d.V1_DeliveryDataID,
                    Attachments = d.Attachments,
                    ChannelID = d.ChannelID,
                    CompanyID = d.CompanyID,
                    CreatedOnUtc = d.CreatedOnUtc,
                    CustomerID = d.CustomerID,
                    FormatID = d.FormatID,
                    LanguageID = d.LanguageID,
                    MaxRetries = d.MaxRetries,
                    ModifiedOnUtc = d.ModifiedOnUtc,
                    NotificationEventID = d.NotificationEventID,
                    NotificationTypeCode = d.NotificationTypeCode,
                    OrderID = d.OrderID,
                    ParentMessageID = d.ParentMessageID,
                    Priority = d.Priority,
                    QueueID = d.QueueID,
                    Recipient = d.Recipient,
                    Retries = d.Retries,
                    Sender = d.Sender,
                    ServiceID = d.ServiceID,
                    ServiceTypeCode = d.ServiceTypeCode,
                    StatusID = d.StatusID,
                    CreatedBy = d.CreatedBy,
                    ModifiedBy = d.ModifiedBy,
                    TemplatedTitle = d.TemplatedTitle,
                    ContractCode = d.ContractCode,
                    UniqueContextCode = d.UniqueContextCode,
                    CertificationTypeID = d.CertificationTypeID,
                    LanguageIsoCode = d.LanguageIsoCode,
                    Error = d.Error,
                    ReplyTo = d.ReplyTo
                }).ToList();
            }

            return new PagedResult<DeliveryDataV2Base>
            {
                PageNum = pageNum,
                PageSize = pageSize,
                TotalItems = count,
                Items = result
            };
        }

        public DeliveryDataV2 GetDeliveryDataDetails(long id, List<string> serviceTypeCodes = null)
        {
            var query = DeliveryDataCollection.AsQueryable().Where(d => d.DeliveryDataID == id);

            if (serviceTypeCodes != null && serviceTypeCodes.Any())
                query = query.Where(d => serviceTypeCodes.Contains(d.ServiceTypeCode));

            return query.SingleOrDefault();
        }

        public void UpdateManyDeliveryData(List<DeliveryDataV2> values)
        {
            DeliveryDataCollection.BulkWrite(values
                .Select(source => new ReplaceOneModel<DeliveryDataV2>(Builders<DeliveryDataV2>.Filter.Eq(dest => dest.DeliveryDataID, source.DeliveryDataID), source) { IsUpsert = true }));
        }

        #endregion

        #region NotificationEvents Methods

        public bool ExistsNotificationEvent(long notificationEventID)
        {
            return NotificationEventCollection.AsQueryable().Any(ne => ne.NotificationEventID == notificationEventID);
        }

        public void UpdateManyNotificationEvents(List<NotificationEvent> values)
        {
            NotificationEventCollection.BulkWrite(values
                .Select(source => new ReplaceOneModel<NotificationEvent>(Builders<NotificationEvent>.Filter.Eq(dest => dest.NotificationEventID, source.NotificationEventID), source) { IsUpsert = true }));
        }

        public bool IsNotificationSent(string serviceTypeCode, string notificationTypeCode, string orderId, int? serviceId,
            string contractCode, string uniqueContextCode)
        {
            var filters = new List<FilterDefinition<NotificationEvent>>()
            {
                Builders<NotificationEvent>.Filter.Eq(ne => ne.ServiceTypeCode, serviceTypeCode),
                Builders<NotificationEvent>.Filter.Eq(ne => ne.NotificationTypeCode, notificationTypeCode)
            };

            if (!string.IsNullOrEmpty(orderId))
                filters.Add(Builders<NotificationEvent>.Filter.Eq(ne => ne.OrderID, orderId));
            if (serviceId != null)
                filters.Add(Builders<NotificationEvent>.Filter.Eq(ne => ne.ServiceID, serviceId));
            if (!string.IsNullOrEmpty(contractCode))
                filters.Add(Builders<NotificationEvent>.Filter.Eq(ne => ne.ContractCode, contractCode));
            if (!string.IsNullOrEmpty(uniqueContextCode))
                filters.Add(Builders<NotificationEvent>.Filter.Eq(ne => ne.UniqueContextCode, uniqueContextCode));

            var filter = Builders<NotificationEvent>.Filter.And(filters);
            var cursor = NotificationEventCollection.Find(filter).Limit(1);
            return cursor.Any();
        }

        #endregion
    }
}
