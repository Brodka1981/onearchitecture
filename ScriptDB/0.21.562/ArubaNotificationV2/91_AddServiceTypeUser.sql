SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE [ArubaNotificationV2]
GO

DECLARE @ServiceTypeCode VARCHAR(50) = 'CommercialContract',
		@Username NVARCHAR(50) = 'admin-intranet@aruba.it';

DECLARE @ServiceTypeID INT
SELECT @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = @ServiceTypeCode

IF @ServiceTypeID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM [ServiceTypeUsers] WHERE [ServiceTypeID] = @ServiceTypeID AND [Username] = @Username)
BEGIN
	INSERT INTO [dbo].[ServiceTypeUsers]
			   ([ServiceTypeID]
			   ,[Username]
			   ,[CreatedOnUtc]
			   ,[CreatedBy])
		 VALUES 
			   (@ServiceTypeID
			   ,@Username
			   ,GETUTCDATE()
			   ,'System')
END

COMMIT
GO
