SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetServiceTypeDetails')
	DROP PROCEDURE [dbo].[USP_Notifications_GetServiceTypeDetails]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetServiceTypeDetails]
	@ServiceTypeID INT,
	@UserName NVARCHAR(50) = NULL,
	@CheckScope BIT = 0
AS
BEGIN
	
	IF NOT EXISTS(SELECT ServiceTypeID FROM ServiceTypes WHERE ServiceTypeID = @ServiceTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END

	IF(@CheckScope = 1)
	BEGIN
		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END

	SELECT [ServiceTypeID]
		  ,[ServiceTypeCode]
		  ,[Description]
		  ,[CreatedOnUtc]
		  ,[CreatedBy]
		  ,[ModifiedOnUtc]
		  ,[ModifiedBy]
	  FROM [ServiceTypes]
	 WHERE [ServiceTypeID] = @ServiceTypeID
END
GO

COMMIT TRAN
GO
