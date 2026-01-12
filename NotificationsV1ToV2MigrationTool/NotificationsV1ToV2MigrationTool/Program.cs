using MongoDB.Driver;
using MongoDB.Driver.Linq;
using NotificationsV1;
using NotificationsV2;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using static NotificationsV1ToV2MigrationTool.ConsoleLogging;

namespace NotificationsV1ToV2MigrationTool
{
    class Program
    {
        static IMongoCollection<MongoDeliveryDataV1> DeliveryDataV1Collection;
        static IMongoCollection<MongoNotificationEventV2> NotificationEventV2Collection;
        static IMongoCollection<MongoDeliveryDataV2> DeliveryDataV2Collection;
        static IMongoCollection<DataSyncOperationBaseV2> DataSyncOpV2Collection;

        static void InitMongoConnections()
        {
            var mongoV1ConnectionString = ConfigurationManager.ConnectionStrings["MongoV1"].ConnectionString;
            var mongoV1DatabaseName = ConfigurationManager.AppSettings["MongoV1DatabaseName"];
            var mongoV1Settings = MongoClientSettings.FromUrl(new MongoUrl(mongoV1ConnectionString));
            mongoV1Settings.WriteConcern = new WriteConcern("majority", journal: true);

            var mongoV2ConnectionString = ConfigurationManager.ConnectionStrings["MongoV2"].ConnectionString;
            var mongoV2DatabaseName = ConfigurationManager.AppSettings["MongoV2DatabaseName"];
            var mongoV2Settings = MongoClientSettings.FromUrl(new MongoUrl(mongoV2ConnectionString));
            mongoV2Settings.WriteConcern = new WriteConcern("majority", journal: true);

            var mongoV1 = new MongoClient(mongoV1Settings);
            var dbV1 = mongoV1.GetDatabase(mongoV1DatabaseName);
            DeliveryDataV1Collection = dbV1.GetCollection<MongoDeliveryDataV1>("DeliveryData");

            var mongoV2 = new MongoClient(mongoV2Settings);
            var dbV2 = mongoV2.GetDatabase(mongoV2DatabaseName);
            NotificationEventV2Collection = dbV2.GetCollection<MongoNotificationEventV2>("NotificationEvents");
            DeliveryDataV2Collection = dbV2.GetCollection<MongoDeliveryDataV2>("DeliveryData");
            DataSyncOpV2Collection = dbV2.GetCollection<DataSyncOperationBaseV2>("DataSyncOperation");

            //indici
            NotificationEventV2Collection.Indexes
                .CreateOne(
                    Builders<MongoNotificationEventV2>.IndexKeys.Ascending(m => m.V1_NotificationEventID),
                    new CreateIndexOptions { Name = "idx_V1_NotificationEventID" });

            DeliveryDataV2Collection.Indexes
                .CreateOne(
                    Builders<MongoDeliveryDataV2>.IndexKeys.Ascending(m => m.V1_DeliveryDataID),
                    new CreateIndexOptions { Name = "idx_V1_DeliveryDataID" });
        }

        static void Main(string[] args)
        {
            Console.Clear();

            using (var v1Context = new NotificationsV1Context())
            using (var v2Context = new NotificationsV2Context())
            using (var msgBrokerContext = new ArubaMessageBrokerEntities())
            {
                InitMongoConnections();

                var syncSchedulerManager = new SyncSchedulerManager(msgBrokerContext, DataSyncOpV2Collection);
                var suspendSyncResult = syncSchedulerManager.SuspendSync();
                if (!suspendSyncResult.IsSuccessful)
                {
                    Error(suspendSyncResult.Message);
                    Console.ReadLine();
                    return;
                }

                try
                {
                    ConsoleLogging.SetStartTime();

                    Info($"Selezione delle notification events in corso...");
                    var notificationsCollection = new NotificationsToMigrateCollection(v1Context, 
                        DeliveryDataV1Collection, MigrationConfig.DeleteNotificationV1Data);

                    foreach (var notificationBulk in notificationsCollection)
                    {
                        using (var transaction = v2Context.Database.BeginTransaction())
                        {
                            foreach (var notificationData in notificationBulk.Notifications)
                            {
                                var notificationEvent = notificationData.NotificationEvent;
                                var deliveryDataToMigrate = notificationData.DeliveryData;

                                ConsoleLogging.IncrementCurrentNotificationEventBy(1);

                                Info($"Migrazione notification event con ID {notificationEvent.NotificationEventID}");

                                var idsReserver = new NotificationIdsReserver(v2Context);

                                var serviceNotificationTypeCodeTuple = MigrationConfig.GetServiceAndNotificationTypeCode(
                                                                            notificationEvent.Notification.ServiceTypeID,
                                                                                notificationEvent.Notification.NotificationTypeID);

                                bool alreadyExists;
                                var notificationEventV2 = InsertIntoMongoV2(idsReserver, notificationEvent, 
                                    serviceNotificationTypeCodeTuple, out alreadyExists);

                                foreach (var deliveryData in deliveryDataToMigrate)
                                {
                                    Info($"Migrazione delivery data con ID {deliveryData.ID}");
                                    InsertIntoMongoV2(idsReserver, deliveryData, notificationEventV2, ref alreadyExists);
                                }

                                idsReserver.DeleteRecords();

                                ConsoleLogging.UpdateTime();
                            }

                            Info("Commit della transazione in corso...");
                            transaction.Commit();
                            Info("Transazione committata!");

                            if (MigrationConfig.DeleteNotificationV1Data)
                            {
                                Info("Cancellazione dati in corso...");
                                DeleteFromV1(v1Context, notificationBulk.Notifications);
                                Info("Cancellazione dati completata!");
                            }
                        }
                    }
                    if (notificationsCollection.SkippedAtLeastOneNotificationEvent)
                        Warn("Notifiche in V1 non completate. Riprovare più tardi.");
                    else
                        Info("Tutte le notifiche sono state migrate correttamente!");
                }
                finally
                {
                    syncSchedulerManager.RestoreSync();
                }
            }
            Info("Premere invio per uscire...");
            Console.ReadLine();
        }

        static void InsertIntoMongoV2(NotificationIdsReserver idsReserver,
            MongoDeliveryDataV1 ddV1, MongoNotificationEventV2 neV2, ref bool alreadyExistsNE)
        {
            //check exists 
            var ddV2 = DeliveryDataV2Collection.AsQueryable().FirstOrDefault(d => d.V1_DeliveryDataID == ddV1.ID);
            if (ddV2 == null)
            {
                var id = idsReserver.ReserveAndGetIdForDeliveryData(neV2.NotificationEventID, alreadyExistsNE);
                ddV2 = new MongoDeliveryDataV2(ddV1, id, neV2);
                DeliveryDataV2Collection.InsertOne(ddV2);
                alreadyExistsNE = false;
            }
            else
            {
                Info($"Delivery data con ID {ddV2.DeliveryDataID} già esistente del db di dest.");
            }
        }

        static MongoNotificationEventV2 InsertIntoMongoV2(NotificationIdsReserver idsReserver,
            NotificationsV1.NotificationEvent neV1, 
            MigrationConfig.ServiceNotificationTypeCodeTuple serviceNotificationTypeCodeTuple,
            out bool alreadyExists)
        {
            //check exists
            var neV2 = NotificationEventV2Collection.AsQueryable().FirstOrDefault(n => n.V1_NotificationEventID == neV1.NotificationEventID);
            if (neV2 == null)
            {
                var id = idsReserver.ReserveAndGetIdForNotificationEvent();
                neV2 = new MongoNotificationEventV2(neV1, id, serviceNotificationTypeCodeTuple.NotificationTypeCode,
                    serviceNotificationTypeCodeTuple.ServiceTypeCode);
                NotificationEventV2Collection.InsertOne(neV2);
                alreadyExists = false;
            }
            else
            {
                Info($"Notification event con ID {neV2.NotificationEventID} già esistente nel db di dest.");
                alreadyExists = true;
            }

            return neV2;
        }

        static void DeleteFromV1(NotificationsV1Context ctxV1, IEnumerable<NotificationsData> bulk)
        {
            Info("Cancellazione dati su MongoDB V1...");
            var ids = bulk.SelectMany(b => b.DeliveryData).Select(dd => dd.ID).ToList();
            DeliveryDataV1Collection.DeleteMany(ddV1 => ids.Contains(ddV1.ID));
            Info("Cancellazione dati su SQL V1...");
            ctxV1.NotificationEvents.RemoveRange(bulk.Select(b => b.NotificationEvent));
            ctxV1.SaveChanges();
        }
    }
}
