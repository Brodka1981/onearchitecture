SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = '_temp_AddServiceTypeUser')
	DROP PROCEDURE [dbo].[_temp_AddServiceTypeUser]
GO

CREATE PROCEDURE [dbo].[_temp_AddServiceTypeUser]
	@ServiceTypeCode VARCHAR(50),
	@Username NVARCHAR(50)
AS
BEGIN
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
END
GO


EXEC [_temp_AddServiceTypeUser] 'SPID', 'esecurity-ntfuser@aruba.it';
EXEC [_temp_AddServiceTypeUser] 'SPID', 'admin-intranet@aruba.it';


DROP PROCEDURE [dbo].[_temp_AddServiceTypeUser]
GO

COMMIT
GO
