SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = '_temp_AddServiceTypeProvider')
	DROP PROCEDURE [dbo].[_temp_AddServiceTypeProvider]
GO

CREATE PROCEDURE [dbo].[_temp_AddServiceTypeProvider]
	@ServiceTypeCode VARCHAR(50),
	@ProviderDesc NVARCHAR(255),
	@Sender VARCHAR(255),
	@UserName NVARCHAR(50)
AS
BEGIN
	
	DECLARE @ProviderID INT, @ServiceTypeID INT;

	SELECT @ProviderID = [ProviderID] FROM [DeliveryProviders] WHERE [Description] = @ProviderDesc
	SELECT @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = @ServiceTypeCode


	IF NOT EXISTS(SELECT TOP 1 1 FROM [ServiceTypeProviders] WHERE [ServiceTypeID] = @ServiceTypeID AND [ProviderID] = @ProviderID)
	BEGIN

		INSERT INTO [ServiceTypeProviders]
				   ([ServiceTypeID]
				   ,[ProviderID]
				   ,[Sender]
				   ,[CreatedOnUtc]
				   ,[CreatedBy]
				   ,[ModifiedOnUtc]
				   ,[ModifiedBy])
			 VALUES
				   (@ServiceTypeID
				   ,@ProviderID
				   ,@Sender
				   ,GETUTCDATE()
				   ,@UserName
				   ,NULL
				   ,NULL)
	END
END
GO


EXEC [_temp_AddServiceTypeProvider] 'SPID', 'Aruba Smtp Provider', 'comunicazioni@staff.aruba.it', 'Release: "ESec_Spid_MigrToNtfV2"';
EXEC [_temp_AddServiceTypeProvider] 'SPID', 'Aruba Smtp Pec', 'comunicazioni@pec.staff.aruba.it', 'Release: "ESec_Spid_MigrToNtfV2"';


DROP PROCEDURE [dbo].[_temp_AddServiceTypeProvider]
GO

COMMIT
GO
