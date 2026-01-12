using NotificationsV2;
using System;
using System.Collections.Generic;

namespace NotificationsV1ToV2MigrationTool
{
    sealed class NotificationIdsReserver
    {
        readonly NotificationsV2Context _ctx;
        readonly List<DeliveryData> _deliveryDataCollection;
        NotificationEvent _notificationEvent;

        public NotificationIdsReserver(NotificationsV2Context ctx)
        {
            _ctx = ctx;
            _deliveryDataCollection = new List<DeliveryData>();
        }

        public int ReserveAndGetIdForNotificationEvent(int notificationEventId = 0)
        {
            if (_notificationEvent != null)
                throw new Exception("NotificationEvent Id già generato!");

            _notificationEvent = _ctx.NotificationEvents.Add(new NotificationEvent
            {
                NotificationEventID = notificationEventId,
                NotificationTypeCode = "DUMMY",
                ServiceTypeCode = "DUMMY",
                CreatedBy = "MIGRATIONTOOL",
                CreatedOnUtc = DateTime.UtcNow
            });
            _ctx.SaveChanges();
            return _notificationEvent.NotificationEventID;
        }

        private void InsertDummyNotificationEvent(int notificationEventId)
        {
            _ctx.Database.ExecuteSqlCommand($@"SET IDENTITY_INSERT [NotificationEvents] ON;

INSERT INTO [dbo].[NotificationEvents]
           ([NotificationEventID]
		   ,[ServiceTypeCode]
           ,[NotificationTypeCode]
           ,[Priority]
           ,[MaxRetries]
           ,[CreatedOnUtc]
           ,[CreatedBy])
     VALUES
           ({notificationEventId}
		   ,'DUMMY'
           ,'DUMMY'
           ,0
           ,0
           ,GETUTCDATE()
           ,'MIGRATIONTOOL');

SET IDENTITY_INSERT [NotificationEvents] OFF;");
        }

        public int ReserveAndGetIdForDeliveryData(int notificationEventId, bool alreadyExistsNE)
        {
            if (alreadyExistsNE)
            {
                InsertDummyNotificationEvent(notificationEventId);
            }

            var dd = _ctx.DeliveryDatas.Add(new DeliveryData
            {
                NotificationEventID = notificationEventId,
                StatusID = 3, //Delivered
                ChannelID = 1, // Mail
                FormatID = 1, // PlainText
                LanguageID = 1, //
                Recipient = "DUMMY",
                TemplatedContent = "DUMMY",
                CreatedBy = "MIGRATIONTOOL",
                CreatedOnUtc = DateTime.UtcNow,   
                CertificationTypeID = 0
            });
            _ctx.SaveChanges();
            _deliveryDataCollection.Add(dd);
            return dd.DeliveryDataID;
        }

        public void DeleteRecords()
        {
            if (_notificationEvent != null)
                _ctx.NotificationEvents.Remove(_notificationEvent);

            foreach (var dd in _deliveryDataCollection)
                _ctx.DeliveryDatas.Remove(dd);

            _ctx.SaveChanges();
        }
    }
}
