SET XACT_ABORT ON
BEGIN TRAN
 
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT * FROM SYS.OBJECTS WHERE TYPE = 'P' AND NAME = 'USP_GetServiceExpiryNotificationRecipients')
    DROP PROCEDURE [dbo].[USP_GetServiceExpiryNotificationRecipients]
GO
 
CREATE PROCEDURE [dbo].[USP_GetServiceExpiryNotificationRecipients]
	@channelType NVARCHAR(50),
	@productCode NVARCHAR(50),
    @errorDesc NVARCHAR(MAX) OUT,
    @returnValue INT OUT
AS
BEGIN
	
	SELECT [ChannelType]
      ,[ProductCode]
      ,[RecipientCode]
      ,[Index]
  FROM [ArubaDelivery].[dbo].[ServiceExpiryNotificationChannelRecipient]
  WHERE ChannelType = @channelType
  AND productCode = @productCode
  ORDER BY [Index]
 
   SET @returnValue = 1
END
GO
 
COMMIT TRAN
GO