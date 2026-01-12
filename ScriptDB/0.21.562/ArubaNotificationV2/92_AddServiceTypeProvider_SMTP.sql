SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE [ArubaNotificationV2]
GO

DECLARE @ServiceTypeCode VARCHAR(50) = 'CommercialContract',
		@UserName NVARCHAR(50) = 'Release: "CommercialContracts_NotificationFlow_Release2"',
		@ProviderName VARCHAR(50) = 'Aruba Smtp Provider',
		@Sender VARCHAR(255) = 'comunicazioni@staff.aruba.it',
		@ServiceTypeID INT,
		@ProviderID INT;


SELECT @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = @ServiceTypeCode
SELECT TOP 1 @ProviderID = [ProviderID] FROM [DeliveryProviders] WHERE [Name] = @ProviderName

IF(@ServiceTypeID IS NULL)
BEGIN
	RAISERROR('ServiceType not found!!!!!', 16, 1);
	RETURN;
END

IF(@ProviderID IS NULL)
BEGIN
	RAISERROR('DeliveryProvider not found!!!!!', 16, 1);
	RETURN;
END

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
ELSE
BEGIN
	UPDATE [ServiceTypeProviders]
	   SET [Sender] = @Sender
		  ,[ModifiedOnUtc] = GETUTCDATE()
		  ,[ModifiedBy] = @UserName
	 WHERE [ServiceTypeID] = @ServiceTypeID
	   AND [ProviderID] = @ProviderID
	   AND [Sender] != @Sender
END

COMMIT
GO
