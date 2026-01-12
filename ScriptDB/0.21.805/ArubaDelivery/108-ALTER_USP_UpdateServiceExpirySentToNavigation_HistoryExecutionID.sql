USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_UpdateServiceExpirySentToNavigation]    Script Date: 08/04/2021 11:33:02 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_UpdateServiceExpirySentToNavigation')
    DROP PROCEDURE [dbo].[USP_UpdateServiceExpirySentToNavigation]
GO
 

CREATE PROCEDURE [dbo].[USP_UpdateServiceExpirySentToNavigation]
	@historyID INT,
	@historyExecutionID INT,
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
           ,[Address]
		   ,[SentDate]
		   ,[ServiceExpiryNotificationHistoryExecutionID])
     VALUES
           (@historyID
           ,@serviceId
		   ,@serviceType
           ,@expireDate
           ,@sentToNotification
           ,@address
		   ,GETDATE()
		   ,@historyExecutionID)
	END
	ELSE
	BEGIN
		UPDATE		[dbo].[ServiceExpiryNotificationHistoryDetail]
			SET		[SentToNotification] = @sentToNotification
			WHERE	[ServiceExpiryNotificationHistoryID] = @historyID
			AND		[ServiceId] = @serviceId
			AND		[ServiceType] = @serviceType
			AND		[ExpireDate] = @expireDate
			AND		[SentDate] = GETDATE()
			AND 	[ServiceExpiryNotificationHistoryExecutionID] = @historyExecutionID

	END

END
GO


