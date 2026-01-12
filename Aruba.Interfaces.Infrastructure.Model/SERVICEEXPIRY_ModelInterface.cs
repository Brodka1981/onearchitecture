using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.FullDAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Infrastructure.Model
{
    public class SERVICEEXPIRY_ModelInterface: SERVICEEXPIRY_ReadModelInterface
    {
        ArubaDeliveryFullDAL dalDelivery = new ArubaDeliveryFullDAL();

        public SERVICEEXPIRY_ModelInterface(UserContext userContext) : base(userContext)
        {
            base.SetDal(dalDelivery);
        }

        #region Configurations

        public int PostConfiguration(string productCode, string productName, int productType, int userDataSourceType, string userDataSourceIdentifier, int serviceDataSourceType, string serviceDataSourceIdentifier, string defaultLanguagecode)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalDelivery.Context.USP_ServiceExpiry_PostConfiguration(
                    productCode,
                    productName,
                    productType,
                    userDataSourceType,
                    userDataSourceIdentifier,
                    serviceDataSourceType,
                    serviceDataSourceIdentifier,
                    defaultLanguagecode);
            });
        }

        public int PutConfiguration(string productCode, string productName, int productType, int userDataSourceType, string userDataSourceIdentifier, int serviceDataSourceType, string serviceDataSourceIdentifier, string defaultLanguagecode)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalDelivery.Context.USP_ServiceExpiry_PutConfiguration(
                    productCode,
                    productName,
                    productType,
                    userDataSourceType,
                    userDataSourceIdentifier,
                    serviceDataSourceType,
                    serviceDataSourceIdentifier,
                    defaultLanguagecode);
            });
        }

        public void DeleteConfiguration(string productCode)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalDelivery.Context.USP_ServiceExpiry_DeleteConfiguration(productCode);
            });
        }

        #endregion

        #region Channels

        public int PostChannel(string channelType, string productCode, string aN2CompanyId, string aN2ServiceType, string aN2NotificationTypeSingle, string aN2NotificationTypeMultiple, string sendOnWeekDays, string sendBetweenHours, bool isEnabled)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalDelivery.Context.USP_ServiceExpiry_PostChannel(
                    channelType,
                    productCode,
                    aN2CompanyId,
                    aN2ServiceType,
                    aN2NotificationTypeSingle,
                    aN2NotificationTypeMultiple,
                    sendOnWeekDays,
                    sendBetweenHours,
                    isEnabled);
            });
        }

        public int PutChannel(string channelType, string productCode, string aN2CompanyId, string aN2ServiceType, string aN2NotificationTypeSingle, string aN2NotificationTypeMultiple, string sendOnWeekDays, string sendBetweenHours, bool isEnabled)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalDelivery.Context.USP_ServiceExpiry_PutChannel(
                    channelType,
                    productCode,
                    aN2CompanyId,
                    aN2ServiceType,
                    aN2NotificationTypeSingle,
                    aN2NotificationTypeMultiple,
                    sendOnWeekDays,
                    sendBetweenHours,
                    isEnabled);
            });
        }

        public void DeleteChannel(string channelType, string productCode)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalDelivery.Context.USP_ServiceExpiry_DeleteChannel(channelType, productCode);
            });
        }

        #endregion

        #region ChannelRecipients

        public int PostChannelRecipient(string channelType, string productCode, string recipientCode, int index)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalDelivery.Context.USP_ServiceExpiry_PostChannelRecipient(
                    channelType,
                    productCode,
                    recipientCode,
                    index);
            });
        }

        public int PutChannelRecipient(string channelType, string productCode, string recipientCode, int index)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalDelivery.Context.USP_ServiceExpiry_PutChannelRecipient(
                    channelType,
                    productCode,
                    recipientCode,
                    index);
            });
        }

        public void DeleteChannelRecipient(string channelType, string productCode, string recipientCode)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalDelivery.Context.USP_ServiceExpiry_DeleteChannelRecipient(channelType, productCode, recipientCode);
            });
        }

        #endregion

        #region Windows

        public int PostWindow(string channelType, string productCode, Guid windowID, int threshold, int duration)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalDelivery.Context.USP_ServiceExpiry_PostWindow(
                    channelType,
                    productCode,
                    windowID,
                    threshold,
                    duration);
            });
        }

        public int PutWindow(string channelType, string productCode, Guid windowID, int threshold, int duration)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalDelivery.Context.USP_ServiceExpiry_PutWindow(
                    channelType,
                    productCode,
                    windowID,
                    threshold,
                    duration);
            });
        }

        public void DeleteWindow(string channelType, string productCode, Guid windowID)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalDelivery.Context.USP_ServiceExpiry_DeleteWindow(channelType, productCode, windowID);
            });
        }

        #endregion

        #region AvailableLanguages

        public int PostAvailableLanguage(string languageCode, string languageName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalDelivery.Context.USP_ServiceExpiry_PostAvailableLanguage(
                    languageCode,
                    languageName);
            });
        }

        public int PutAvailableLanguage(string languageCode, string languageName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalDelivery.Context.USP_ServiceExpiry_PutAvailableLanguage(
                    languageCode,
                    languageName);
            });
        }

        public void DeleteAvailableLanguage(string languageCode)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalDelivery.Context.USP_ServiceExpiry_DeleteAvailableLanguage(languageCode);
            });
        }

        #endregion
    }
}
