SET XACT_ABORT ON
BEGIN TRAN
 
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT * FROM SYS.OBJECTS WHERE TYPE = 'P' AND NAME = 'USP_GetExpiryNotificationWindowHistoryID')
    DROP PROCEDURE [dbo].[USP_GetExpiryNotificationWindowHistoryID]
GO
 
CREATE PROCEDURE [dbo].[USP_GetExpiryNotificationWindowHistoryID]
	@channelType NVARCHAR(50),
	@productCode NVARCHAR(50),
	@windowID UNIQUEIDENTIFIER
AS
BEGIN

	SELECT ServiceExpiryNotificationHistoryID
	FROM [dbo].[ServiceExpiryNotificationHistory]
	WHERE ProductCode = @productCode
	AND ChannelType = @channelType
	AND WindowID = @windowID

END
GO
 
COMMIT TRAN
GO