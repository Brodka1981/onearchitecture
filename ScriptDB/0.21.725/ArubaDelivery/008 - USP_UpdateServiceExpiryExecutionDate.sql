USE [ArubaDelivery]
GO

 
IF EXISTS (SELECT * FROM SYS.OBJECTS WHERE TYPE = 'P' AND NAME = 'USP_UpdateServiceExpiryExecutionDate')
    DROP PROCEDURE [dbo].[USP_UpdateServiceExpiryExecutionDate]
GO
 
CREATE PROCEDURE [dbo].[USP_UpdateServiceExpiryExecutionDate]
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

		SELECT @historyId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		UPDATE	[dbo].[ServiceExpiryNotificationHistory]
			SET	[ExecutionDate] = GETDATE()
			WHERE [ServiceExpiryNotificationHistoryID] = @historyId
		SELECT @historyId
	END

END
