SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_IsNotificationSent')
	DROP PROCEDURE [dbo].[USP_Notifications_IsNotificationSent]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_IsNotificationSent]
	@ServiceTypeCode VARCHAR(50),
	@NotificationTypeCode VARCHAR(50),
	@OrderID VARCHAR(50) = NULL,
	@ServiceID INT = NULL,
	@ContractCode VARCHAR(50) = NULL,
	@UniqueContextCode VARCHAR(50) = NULL
AS	
BEGIN

	IF EXISTS (
		SELECT TOP 1 1
		  FROM [NotificationEvents]
		 WHERE [ServiceTypeCode] = @ServiceTypeCode
		   AND [NotificationTypeCode] = @NotificationTypeCode
		   AND (@OrderID IS NULL OR [OrderID] = @OrderID)
		   AND (@ServiceID IS NULL OR [ServiceID] = @ServiceID)
		   AND (@ContractCode IS NULL OR [ContractCode] = @ContractCode)
		   AND (@UniqueContextCode IS NULL OR [UniqueContextCode] = @UniqueContextCode)
	)
	BEGIN
		SELECT CAST(1 AS BIT)
	END
	ELSE
	BEGIN
		SELECT CAST(0 AS BIT)
	END

END
GO

COMMIT TRAN
GO
