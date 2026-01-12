using Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.Technorail.DAL;
using System;
using System.Data.Entity.Core.Objects;
using System.Linq;

namespace Aruba.Interfaces.Infrastructure.Model
{
    public class SERVICEEXPIRY_ReadModelInterface : InfrastructureModelInterfaceBase
    {
        ArubaDeliveryReadDAL dalDelivery = new ArubaDeliveryReadDAL();
        ArubaTechnorailDAL dalTechnorail = new ArubaTechnorailDAL();

        public SERVICEEXPIRY_ReadModelInterface(UserContext userContext) : base(userContext)
        { }

        protected void SetDal(ArubaDeliveryReadDAL dal)
        {
            dalDelivery = dal;
        }

        #region Configurations

        public PaginatedResult<ServiceExpiryConfiguration> GetConfigurations(int pageNum, int pageSize, string contains = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() => {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var configs = dalDelivery.Context.USP_ServiceExpiry_GetConfigurations(contains, sortBy, sortMode, pageNum, pageSize, totRec)
                                .Select(x => new ServiceExpiryConfiguration
                                {
                                    ProductCode = x.ProductCode,
                                    ProductType = x.ProductType,
                                    ProductName = x.ProductName,
                                    ServiceDataSourceIdentifier = x.ServiceDataSourceIdentifier,
                                    ServiceDataSourceType = x.ServiceDataSourceType,
                                    UserDataSourceIdentifier = x.UserDataSourceIdentifier,
                                    UserDataSourceType = x.UserDataSourceType,
                                    DefaultLanguageCode = x.DefaultLanguageCode
                                }).ToList();

                return new PaginatedResult<ServiceExpiryConfiguration>
                {
                    Items = configs,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public ServiceExpiryConfiguration GetConfigurationDetails(string productCode)
        {
            return RemapInfrastructureSqlException(() => {
                return dalDelivery.Context.USP_ServiceExpiry_GetConfigurationDetails(productCode)
                    .Select(x => new ServiceExpiryConfiguration
                    {
                        ProductCode = x.ProductCode,
                        ProductName = x.ProductName,
                        ProductType = x.ProductType,
                        ServiceDataSourceType = x.ServiceDataSourceType,
                        ServiceDataSourceIdentifier = x.ServiceDataSourceIdentifier,
                        UserDataSourceType = x.UserDataSourceType,
                        UserDataSourceIdentifier = x.UserDataSourceIdentifier,
                        DefaultLanguageCode = x.DefaultLanguageCode
                    }).FirstOrDefault();
            });
        }

        #endregion

        #region Channels

        public PaginatedResult<ServiceExpiryChannel> GetChannels(int pageNum, int pageSize, string contains = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() => {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var channels = dalDelivery.Context.USP_ServiceExpiry_GetChannels(contains, sortBy, sortMode, pageNum, pageSize, totRec)
                                .Select(x => new ServiceExpiryChannel
                                {
                                    ChannelType = x.ChannelType,
                                    ProductCode = x.ProductCode,
                                    AN2CompanyId = int.Parse(x.AN2CompanyId),
                                    AN2ServiceType = x.AN2ServiceType,
                                    AN2NotificationTypeSingle = x.AN2NotificationTypeSingle,
                                    AN2NotificationTypeMultiple = x.AN2NotificationTypeMultiple,
                                    SendBetweenHours = x.SendBetweenHours,
                                    SendOnWeekDays = x.SendOnWeekDays,
                                    IsEnabled = x.IsEnabled
                                }).ToList();

                return new PaginatedResult<ServiceExpiryChannel>
                {
                    Items = channels,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public ServiceExpiryChannel GetChannelDetails(string channelType, string productCode)
        {
            return RemapInfrastructureSqlException(() => {
                return dalDelivery.Context.USP_ServiceExpiry_GetChannelDetails(channelType, productCode)
                    .Select(x => new ServiceExpiryChannel
                    {
                        ChannelType = x.ChannelType,
                        ProductCode = x.ProductCode,
                        AN2CompanyId = int.Parse(x.AN2CompanyId),
                        AN2ServiceType = x.AN2ServiceType,
                        AN2NotificationTypeSingle = x.AN2NotificationTypeSingle,
                        AN2NotificationTypeMultiple = x.AN2NotificationTypeMultiple,
                        SendBetweenHours = x.SendBetweenHours,
                        SendOnWeekDays = x.SendOnWeekDays,
                        IsEnabled = x.IsEnabled
                    }).FirstOrDefault();
            });
        }

        #endregion

        #region ChannelRecipients

        public PaginatedResult<ServiceExpiryChannelRecipient> GetChannelRecipients(int pageNum, int pageSize, string contains = null, string productCode = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() => {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var channels = dalDelivery.Context.USP_ServiceExpiry_GetChannelRecipients(contains, productCode, sortBy, sortMode, pageNum, pageSize, totRec)
                                .Select(x => new ServiceExpiryChannelRecipient
                                {
                                    ChannelType = x.ChannelType,
                                    ProductCode = x.ProductCode,
                                    RecipientCode = (RecipientCode)Enum.Parse(typeof(RecipientCode), x.RecipientCode, true),
                                    Index = x.Index
                                }).ToList();

                return new PaginatedResult<ServiceExpiryChannelRecipient>
                {
                    Items = channels,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public ServiceExpiryChannelRecipient GetChannelRecipientDetails(string channelType, string productCode, string recipientCode)
        {
            return RemapInfrastructureSqlException(() => {
                return dalDelivery.Context.USP_ServiceExpiry_GetChannelRecipientDetails(channelType, productCode, recipientCode)
                    .Select(x => new ServiceExpiryChannelRecipient
                    {
                        ChannelType = x.ChannelType,
                        ProductCode = x.ProductCode,
                        RecipientCode = (RecipientCode)Enum.Parse(typeof(RecipientCode), x.RecipientCode, true),
                        Index = x.Index
                    }).FirstOrDefault();
            });
        }

        #endregion

        #region Windows

        public PaginatedResult<ServiceExpiryWindow> GetWindows(int pageNum, int pageSize, string contains = null, string productCode = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() => {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var channels = dalDelivery.Context.USP_ServiceExpiry_GetWindows(contains, productCode, sortBy, sortMode, pageNum, pageSize, totRec)
                                .Select(x => new ServiceExpiryWindow
                                {
                                    ChannelType = x.ChannelType,
                                    ProductCode = x.ProductCode,
                                    WindowID = x.WindowID,
                                    Threshold = x.Threshold,
                                    Duration = x.Duration,
                                }).ToList();

                return new PaginatedResult<ServiceExpiryWindow>
                {
                    Items = channels,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public ServiceExpiryWindow GetWindowDetails(string channelType, string productCode, Guid windowID)
        {
            return RemapInfrastructureSqlException(() => {
                return dalDelivery.Context.USP_ServiceExpiry_GetWindowDetails(channelType, productCode, windowID)
                    .Select(x => new ServiceExpiryWindow
                    {
                        ChannelType = x.ChannelType,
                        ProductCode = x.ProductCode,
                        WindowID = x.WindowID,
                        Threshold = x.Threshold,
                        Duration = x.Duration.HasValue ? x.Duration.Value : 0,
                    }).FirstOrDefault();
            });
        }

        #endregion

        #region AvailableLanguages

        public PaginatedResult<AvailableLanguage> GetAvailableLanguages(int pageNum, int pageSize, string contains = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() => {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var availableLanguages = dalDelivery.Context.USP_ServiceExpiry_GetAvailableLanguages(contains, sortBy, sortMode, pageNum, pageSize, totRec)
                                .Select(x => new AvailableLanguage
                                {
                                    LanguageCode = x.LanguageCode,
                                    LanguageName = x.LanguageName,
                                }).ToList();

                return new PaginatedResult<AvailableLanguage>
                {
                    Items = availableLanguages,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public AvailableLanguage GetAvailableLanguageDetails(string languageCode)
        {
            return RemapInfrastructureSqlException(() => {
                return dalDelivery.Context.USP_ServiceExpiry_GetAvailableLanguageDetails(languageCode)
                    .Select(x => new AvailableLanguage
                    {
                        LanguageCode = x.LanguageCode,
                        LanguageName = x.LanguageName,
                    }).FirstOrDefault();
            });
        }

        #endregion

        #region NotificationsSent

        public PaginatedResult<ServiceExpiryNotificationSent> GetNotificationsSent(int pageNum, int pageSize, int? serviceId = null, string serviceTypeName = null,
            DateTime? startDateExpire = null, DateTime? endDateExpire = null, DateTime? startDateSent = null, DateTime? endDateSent = null, string sortBy = null, string sortMode = null)
        {
            var serviceTypes = dalTechnorail.ArubaTechnorailContext.USP_GetServiziAddebitiAutomaticiServiceTypes(null, null).ToList();

            int? serviceTypeCode = null;

            // TODO: Il filtro non funziona per server dedicati perché la stored USP_GetServicesToNotify_SD
            // ora prende il ServiceType da STD_NomeServizio (per questioni legate a serviceTypeId di invoicing)
            if (!string.IsNullOrWhiteSpace(serviceTypeName))
            {
                serviceTypeCode = serviceTypes.FirstOrDefault(s => s.Name.ToLower().Contains(serviceTypeName.ToLower()))?.ServiceType;
            }

            return RemapInfrastructureSqlException(() => {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var channels = dalDelivery.Context.USP_ServiceExpiry_GetNotificationsSent(serviceId, serviceTypeCode, startDateExpire, endDateExpire, startDateSent, endDateSent, sortBy, sortMode, pageNum, pageSize, totRec)
                                .Select(x => new ServiceExpiryNotificationSent
                                {
                                    ServiceId = x.ServiceId,
                                    ServiceTypeId = x.ServiceType,
                                    ServiceTypeName = x.ProductName,
                                    ProductCode = x.ProductCode,
                                    Address = x.Address,
                                    ExpireDate = x.ExpireDate,
                                    SentDate = x.SentDate,
                                    ServiceExpiryNotificationHistoryDetailID = x.ServiceExpiryNotificationHistoryDetailID
                                }).ToList();

                return new PaginatedResult<ServiceExpiryNotificationSent>
                {
                    Items = channels,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        #endregion
    }
}
