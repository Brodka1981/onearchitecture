using System.Collections.Generic;
using MongoEN = Aruba.Notification.MongoDB.DAL.Entities;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.Notification;

namespace Aruba.Interfaces.Infrastructure.Model.Extensions
{
    public static class MongoDBExtensions
    {
        public static RM.DeliveryDataSyncOperationBase Parse(this MongoEN.DeliveryDataSyncOperationBase value)
        {
            if (value == null)
                return null;

            return new RM.DeliveryDataSyncOperationBase
            {
                IsRunning = value.IsRunning,
                StartOnUtc = value.StartOnUtc,
                EndOnUtc = value.EndOnUtc,
                UpdateOnUtc = value.UpdateOnUtc,
                Current = value.Current,
                Total = value.Total,
                Status = (int)value.Status,
                Error = value.Error
            };
        }

        public static RM.DeliveryDataSyncOperation Parse(this MongoEN.DeliveryDataSyncOperation value)
        {
            if (value == null)
                return null;

            return new RM.DeliveryDataSyncOperation
            {
                IsRunning = value.IsRunning,
                StartOnUtc = value.StartOnUtc,
                EndOnUtc = value.EndOnUtc,
                UpdateOnUtc = value.UpdateOnUtc,
                Current = value.Current,
                Total = value.Total,
                Status = (int)value.Status,
                Error = value.Error,
                LastExecution = value.LastExecution.Parse()
            };
        }

        public static RM.DeliveryDataSummary Parse(this MongoEN.DeliveryDataSummary value)
        {
            if (value == null)
                return null;

            return new RM.DeliveryDataSummary
            {
                StatusID = value.StatusID,
                Total = value.Total
            };
        }

        public static RM.DeliveryData Parse(this MongoEN.DeliveryDataBase value)
        {
            if (value == null)
                return null;

            return new RM.DeliveryData
            {
                ID = value.ID,
                NotificationEventID = value.NotificationEventID,
                StatusID = value.StatusID,
                ChannelID = value.ChannelID,
                LanguageID = value.LanguageID,
                Recipient = value.Recipient,
                Sender = value.Sender,
                CreatedOnUtc = value.CreatedOnUtc,
                ModifiedOnUtc = value.ModifiedOnUtc,
                IsCopy = value.IsCopy,
                Title = value.Title,
                OrderID = value.OrderID,
                ServiceID = value.ServiceID
            };
        }

        public static RM.DeliveryDataDetails Parse(this MongoEN.DeliveryData value)
        {
            if (value == null)
                return null;

            return new RM.DeliveryDataDetails
            {
                ID = value.ID,
                NotificationEventID = value.NotificationEventID,
                StatusID = value.StatusID,
                ChannelID = value.ChannelID,
                LanguageID = value.LanguageID,
                Recipient = value.Recipient,
                Sender = value.Sender,
                CreatedOnUtc = value.CreatedOnUtc,
                ModifiedOnUtc = value.ModifiedOnUtc,
                IsCopy = value.IsCopy,
                Title = value.Title,
                Content = value.Content,
                OrderID = value.OrderID,
                ServiceID = value.ServiceID
            };
        }

        public static Common.PaginatedResult<Tout> Parse<Tin, Tout>(this MongoEN.PagedResult<Tin> value, List<Tout> items)
            where Tin : class
            where Tout : class
        {
            if (value == null)
                return null;

            return new Common.PaginatedResult<Tout>
            {
                PageNum = value.PageNum,
                TotalItems = value.TotalItems,
                Items = items
            };
        }

        public static MongoEN.DeliveryDataSyncStatuses ToMongoEntity(this RM.DeliveryDataSyncStatuses value)
        {
            return (MongoEN.DeliveryDataSyncStatuses)((int)value);
        }

        public static MongoEN.DeliveryData ToMongoEntity(this RM.DeliveryDataDetails value)
        {
            if (value == null)
                return null;

            return new MongoEN.DeliveryData
            {
                ID = value.ID,
                NotificationEventID = value.NotificationEventID,
                StatusID = value.StatusID,
                ChannelID = value.ChannelID,
                LanguageID = value.LanguageID,
                Recipient = value.Recipient,
                Sender = value.Sender,
                CreatedOnUtc = value.CreatedOnUtc,
                ModifiedOnUtc = value.ModifiedOnUtc,
                IsCopy = value.IsCopy,
                Title = value.Title,
                Content = value.Content,
                OrderID = value.OrderID,
                ServiceID = value.ServiceID,
                ServiceTypeID = value.ServiceTypeID
            };
        }
    }
}
