using LinqKit;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using MongoDB.Driver;

namespace NotificationsV1ToV2MigrationTool
{
    sealed class NotificationsData
    {
        public NotificationsV1.NotificationEvent NotificationEvent { get; set; }
        public List<MongoDeliveryDataV1> DeliveryData { get; set; }
    }

    sealed class NotificationsBulk
    {
        public IEnumerable<NotificationsData> Notifications { get; private set; }

        public NotificationsBulk()
        {
            Notifications = new List<NotificationsData>();
        }

        public void AddNotification(NotificationsData n)
        {
            ((List<NotificationsData>)Notifications).Add(n);
        }
    }

    sealed class NotificationsToMigrateCollection : IEnumerable<NotificationsBulk>
    {
        const int PageSize = 20;
        readonly NotificationsV1.NotificationsV1Context _v1Context;
        readonly IMongoCollection<MongoDeliveryDataV1> _deliveryDataV1Collection;
        readonly bool _willDeleteNotificationEvents;

        public bool SkippedAtLeastOneNotificationEvent { get; private set; }

        public NotificationsToMigrateCollection(NotificationsV1.NotificationsV1Context v1Context,
            IMongoCollection<MongoDeliveryDataV1> deliveryDataV1Collection, bool willDeleteNotificationEvents)
        {
            SkippedAtLeastOneNotificationEvent = false;
            _v1Context = v1Context;
            _deliveryDataV1Collection = deliveryDataV1Collection;
            _willDeleteNotificationEvents = willDeleteNotificationEvents;
        }

        public IEnumerator<NotificationsBulk> GetEnumerator()
        {
            var serviceNotificationTypeTuples = MigrationConfig.GetAllServiceTypeNotificationTypeIdsTuple();
            var predicate = PredicateBuilder.New<NotificationsV1.NotificationEvent>();
            foreach (var tuple in serviceNotificationTypeTuples)
            {
                predicate = predicate.Or(ne =>
                    (tuple.ServiceTypeId == null || ne.Notification.ServiceTypeID == tuple.ServiceTypeId) &&
                                            ne.Notification.NotificationTypeID == tuple.NotificationTypeId);
            }

            SkippedAtLeastOneNotificationEvent =
                _v1Context.NotificationEvents.AsExpandable()
                .Where(predicate)
                .Where(ne => ne.DeliverDatas.Any())
                .Count() > 0;

            var iteration = 0;

            var query = _v1Context.NotificationEvents
                .Include(ne => ne.Notification)
                .Include(ne => ne.NotificationEventParameters)
                .AsExpandable()
                .Where(predicate)
                .Where(ne => !ne.DeliverDatas.Any());

            ConsoleLogging.NotificationEventsCount = query.Count();

            query = query.OrderBy(ne => ne.NotificationEventID);
            IEnumerable<NotificationsV1.NotificationEvent> notificationEvents;
            while (true)
            {
                ConsoleLogging.Info("Lettura dati in corso...");

                if (_willDeleteNotificationEvents)                
                    notificationEvents = query.Take(PageSize);
                else 
                    notificationEvents = query.Skip(iteration * PageSize).Take(PageSize);

                if (!notificationEvents.Any())
                    break;

                var bulk = new NotificationsBulk();
                foreach (var notificationEvent in notificationEvents)
                {
                    var deliveryDataList = _deliveryDataV1Collection.AsQueryable()
                                    .Where(dd => dd.NotificationEventID == notificationEvent.NotificationEventID)
                                    .ToList();

                    bulk.AddNotification(new NotificationsData
                    {
                        NotificationEvent = notificationEvent,
                        DeliveryData = deliveryDataList
                    });
                }
                yield return bulk;
                iteration++;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }
    }
}
