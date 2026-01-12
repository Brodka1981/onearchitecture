using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System;
using System.Configuration;
using Aruba.Notification.MongoDB.DAL.Entities;

namespace Aruba.Notification.MongoDB.DAL.Contexts
{
    public class MongoDBV2Context
    {
        #region Singleton

        public static MongoDBV2Context Instance { get; private set; }

        static MongoDBV2Context()
        {
            var client = new MongoClient(ConnectionString);
            MapClasses();

            Instance = new MongoDBV2Context();
            Instance.Client = client;
        }
        
        #endregion


        #region Settings

        private static string ConnectionString { get { return ConfigurationManager.ConnectionStrings["ArubaNotificationV2MongoDB"].ConnectionString; } }

        #endregion


        public MongoClient Client { get; private set; }

        public IMongoDatabase DBArubaNotification { get { return Client.GetDatabase("ArubaNotificationV2"); } }


        private MongoDBV2Context()
        { }


        #region Collections

        public IMongoCollection<Entities.DeliveryDataV2> GetDeliveryDataV2Collection(MongoCollectionSettings settings = null)
        {
            return DBArubaNotification.GetCollection<Entities.DeliveryDataV2>("DeliveryData", settings);
        }

        public IMongoCollection<NotificationEvent> GetNotificationEventCollection(MongoCollectionSettings settings = null)
        {
            return DBArubaNotification.GetCollection<Entities.NotificationEvent>("NotificationEvents", settings);
        }

        public IMongoCollection<Entities.DataSyncOperationV2> GetDataSyncOperationCollection(MongoCollectionSettings settings = null)
        {
            return DBArubaNotification.GetCollection<Entities.DataSyncOperationV2>("DataSyncOperation", settings);
        }

        #endregion


        private static void MapClasses()
        {
            BsonClassMap.RegisterClassMap<Entities.DeliveryDataV2>(x => { x.AutoMap(); });
            BsonClassMap.RegisterClassMap<Entities.DataSyncOperationV2>(x => { x.AutoMap(); });
            BsonClassMap.RegisterClassMap<Entities.NotificationEvent>(x => { x.AutoMap(); });
        }
    }
}
