SET XACT_ABORT ON
BEGIN TRAN
 
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT * FROM SYS.OBJECTS WHERE TYPE = 'P' AND NAME = 'USP_GetServiceExpiryHistoryDetail')
    DROP PROCEDURE [dbo].[USP_GetServiceExpiryHistoryDetail]
GO
 
CREATE PROCEDURE [dbo].[USP_GetServiceExpiryHistoryDetail]
	@notificationHistoryID INT,
	@serviceID INT,
	@serviceType INT,
	@expireDate DATETIME
AS
BEGIN

	SELECT TOP 1
      [SentToNotification]
      ,[Address]
	FROM [dbo].[ServiceExpiryNotificationHistoryDetail]
	WHERE ServiceExpiryNotificationHistoryID = @NotificationHistoryID
	AND ServiceId = @serviceID
	AND ServiceType = @serviceType
	AND ExpireDate = @expireDate
END
GO
 
COMMIT TRAN
GO