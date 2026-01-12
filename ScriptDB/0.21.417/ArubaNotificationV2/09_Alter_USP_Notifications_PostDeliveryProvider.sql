SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PostDeliveryProvider')
	DROP PROCEDURE [dbo].[USP_Notifications_PostDeliveryProvider]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PostDeliveryProvider]
	@ProviderTypeID INT,
	@Name VARCHAR(50),
	@Description NVARCHAR(255),
	@ProviderConfig NVARCHAR(MAX),
	@CertificationTypeID INT,
	@UserName NVARCHAR(50),
	@ID INT OUTPUT
AS
BEGIN
	
	IF EXISTS(SELECT TOP 1 1 FROM [DeliveryProviders] WHERE [Name] = @Name)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_DELIVERY_PROVIDER_NAME_ALREADY_EXISTS|Delivery provider already exists for the same name.', 16, 1);
		RETURN;
	END
	
	IF NOT EXISTS(SELECT TOP 1 1 FROM [DeliveryProviderTypes] WHERE [ProviderTypeID] = @ProviderTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER_TYPE|Delivery provider type does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT TOP 1 1 FROM [CertificationTypes] WHERE [CertificationTypeID] = @CertificationTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_CERTIFICATION_TYPE|Certification type does not exist.', 16, 1);
		RETURN;
	END

	INSERT INTO [dbo].[DeliveryProviders]
           ([ProviderTypeID]
		   ,[Name]
           ,[Description]
           ,[ProviderConfig]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[CertificationTypeID])
     VALUES
           (@ProviderTypeID
		   ,@Name
           ,@Description
           ,@ProviderConfig
           ,GETUTCDATE()
           ,@UserName
           ,@CertificationTypeID)
	 
	SET @ID = SCOPE_IDENTITY()
END
GO

COMMIT TRAN
GO
