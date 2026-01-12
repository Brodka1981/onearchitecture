USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM SYS.OBJECTS WHERE TYPE = 'P' AND NAME = 'USP_UpdateServiceExpirySentToNavigation')
    DROP PROCEDURE [dbo].[USP_UpdateServiceExpirySentToNavigation]
GO
 
CREATE PROCEDURE [dbo].[USP_UpdateServiceExpirySentToNavigation]
	@historyID INT,
	@serviceId INT,
	@serviceType INT,
	@expireDate DATETIME,
	@sentToNotification BIT,
	@address NVARCHAR(150)
AS
BEGIN

	IF NOT EXISTS (SELECT * FROM [dbo].[ServiceExpiryNotificationHistoryDetail] WHERE [ServiceExpiryNotificationHistoryID] = @historyID AND [ServiceId] = @serviceId AND [ExpireDate] = @expireDate)
	BEGIN
		INSERT INTO [dbo].[ServiceExpiryNotificationHistoryDetail]
           ([ServiceExpiryNotificationHistoryID]
           ,[ServiceId]
		   ,[ServiceType]
           ,[ExpireDate]
           ,[SentToNotification]
           ,[Address])
     VALUES
           (@historyID
           ,@serviceId
		   ,@serviceType
           ,@expireDate
           ,@sentToNotification
           ,@address)
	END
	ELSE
	BEGIN
		UPDATE		[dbo].[ServiceExpiryNotificationHistoryDetail]
			SET		[SentToNotification] = @sentToNotification
			WHERE	[ServiceExpiryNotificationHistoryID] = @historyID
			AND		[ServiceId] = @serviceId
			AND		[ServiceType] = @serviceType
			AND		[ExpireDate] = @expireDate

	END

END