SET XACT_ABORT ON

BEGIN TRAN

USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM   ArubaDelivery.dbo.ServiceExpiryNotificationConfiguration WHERE ProductCode = 'DOM')
  BEGIN
      INSERT INTO ServiceExpiryNotificationConfiguration
                  (ProductCode,ProductName,ProductType,UserDataSourceType,UserDataSourceIdentifier,ServiceDataSourceType,ServiceDataSourceIdentifier,DefaultLanguageCode)
      VALUES     ('DOM','Hosting',1,1,'[Technorail].[dbo].[USP_GetCustomerServiceContacts]',1,'[Technorail].[dbo].[USP_GetServicesToNotify_Hosting]','IT')



      INSERT INTO ServiceExpiryNotificationChannel
                  (ChannelType,ProductCode,AN2CompanyId,AN2ServiceType,AN2NotificationTypeSingle,AN2NotificationTypeMultiple,SendOnWeekDays,SendBetweenHours,IsEnabled)
      VALUES     ('SMS','DOM','1','ExpiringServices','ExpiringServices',NULL,'MON-FRI','10:00-12:00',1)



      INSERT INTO ServiceExpiryNotificationChannelRecipient
                  (ChannelType,ProductCode,RecipientCode,[Index])
      VALUES     ('SMS','DOM','AccountCell',1)

      INSERT INTO ServiceExpiryNotificationChannelRecipient
                  (ChannelType,ProductCode,RecipientCode,[Index])
      VALUES     ('SMS','DOM','AccountPhone',2)

      INSERT INTO ServiceExpiryNotificationChannelRecipient
                  (ChannelType,ProductCode,RecipientCode,[Index])
      VALUES     ('SMS','DOM','InvoicingCell',3)

      INSERT INTO ServiceExpiryNotificationChannelRecipient
                  (ChannelType,ProductCode,RecipientCode,[Index])
      VALUES     ('SMS','DOM','InvoicingPhone',4)



      INSERT INTO ServiceExpiryNotificationWindow
                  (ChannelType,ProductCode,WindowID,Threshold,Duration)
      VALUES     ('SMS','DOM',Newid(),10,7)
  END

COMMIT TRAN
GO 