using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System.Configuration;

namespace Aruba.Notification.MongoDB.DAL.Contexts
{
    public class MongoDBContext
    {
        #region Singleton

        public static MongoDBContext Instance { get; set; }
        static MongoDBContext()
        {
            var client = new MongoClient(ConnectionString);
            MapClasses();

            Instance = new MongoDBContext();
            Instance.Client = client;
        }

        #endregion


        #region Settings

        private static string ConnectionString { get { return ConfigurationManager.ConnectionStrings["ArubaNotificationMongoDB"].ConnectionString; } }

        #endregion


        public MongoClient Client { get; private set; }

        public IMongoDatabase DBArubaNotification { get { return Client.GetDatabase("ArubaNotification"); } }


        private MongoDBContext()
        { }


        #region Collections

        public IMongoCollection<Entities.DeliveryData> GetDeliveryDataCollection(MongoCollectionSettings settings = null)
        {
            return DBArubaNotification.GetCollection<Entities.DeliveryData>("DeliveryData", settings);
        }

        public IMongoCollection<Entities.DeliveryDataSyncOperation> GetDeliveryDataSyncOperationCollection(MongoCollectionSettings settings = null)
        {
            return DBArubaNotification.GetCollection<Entities.DeliveryDataSyncOperation>("DeliveryDataSyncOperation", settings);
        }

        #endregion


        private static void MapClasses()
        {
            BsonClassMap.RegisterClassMap<Entities.DeliveryData>(x => { x.AutoMap(); });
            BsonClassMap.RegisterClassMap<Entities.DeliveryDataSyncOperation>(x => { x.AutoMap(); });
        }
    }
}
