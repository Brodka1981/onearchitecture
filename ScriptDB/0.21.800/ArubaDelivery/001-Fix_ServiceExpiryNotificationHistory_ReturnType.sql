USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[USP_UpdateServiceExpiryExecutionDate]    Script Date: 18/02/2021 13:16:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[USP_UpdateServiceExpiryExecutionDate]
	@channelType NVARCHAR(50),
	@productCode NVARCHAR(50),
	@windowId UNIQUEIDENTIFIER
AS
BEGIN

SET NOCOUNT ON
	
	DECLARE @historyId INT
	
	SELECT TOP 1 @historyId = [ServiceExpiryNotificationHistoryID] FROM [dbo].[ServiceExpiryNotificationHistory] WHERE [ProductCode] = @ProductCode AND [ChannelType] = @channelType AND [WindowID] = @windowId

	IF NULLIF(@historyId,'') IS NULL
	BEGIN
		INSERT INTO [dbo].[ServiceExpiryNotificationHistory]
			([ProductCode]
			,[ChannelType]
			,[WindowID]
			,[ExecutionDate])
		VALUES
			(@productCode
			,@channelType
			,@windowId
			,GETDATE())
		SET @historyId = SCOPE_IDENTITY()
		SELECT @historyId
	END
	ELSE
	BEGIN
		UPDATE	[dbo].[ServiceExpiryNotificationHistory]
			SET	[ExecutionDate] = GETDATE()
			WHERE [ServiceExpiryNotificationHistoryID] = @historyId
		SELECT @historyId
	END

END
