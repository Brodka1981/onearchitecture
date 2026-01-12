SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

DECLARE @ProviderDesc NVARCHAR(255) = 'Aruba Smtp Pec',
		@ProviderConfig NVARCHAR(MAX) = '{"HostName":"smtpcom.pec.aruba.it","Port":25,"Username":"","Password":{"IsCrypted":false,"SecureData":""},"Domain":null}',
		@CertificationType INT = 1,
		@ServiceTypeCode VARCHAR(50) = 'Conservazione',
		@Sender VARCHAR(255) = 'comunicazioni@pec.staff.aruba.it',
		@UserName NVARCHAR(50) = 'Release: "NotificationsV2_Rev7"',
		@Now DATETIME = GETUTCDATE(),
		@ProviderID INT,
		@ServiceTypeID INT

IF NOT EXISTS(SELECT TOP 1 1 FROM [DeliveryProviders] WHERE [Description] = @ProviderDesc)
BEGIN

	INSERT INTO [DeliveryProviders]
			   ([ProviderTypeID]
			   ,[Description]
			   ,[ProviderConfig]
			   ,[CreatedOnUtc]
			   ,[CreatedBy]
			   ,[ModifiedOnUtc]
			   ,[ModifiedBy]
			   ,[CertificationTypeID])
		 VALUES
			   (1
			   ,@ProviderDesc
			   ,@ProviderConfig
			   ,@Now
			   ,@UserName
			   ,NULL
			   ,NULL
			   ,@CertificationType)
END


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
			   ,@Now
			   ,@UserName
			   ,NULL
			   ,NULL)
END
GO


COMMIT
GO
