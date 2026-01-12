SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetSendingProviderInfo')
	DROP PROCEDURE [dbo].[USP_Notifications_GetSendingProviderInfo]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetSendingProviderInfo]
	@ServiceTypeID INT,
	@ChannelID INT,
	@CertificationTypeID INT
AS
BEGIN
	
	IF NOT EXISTS(SELECT * FROM [ServiceTypes] WHERE [ServiceTypeID] = @ServiceTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END


		SELECT  p.ProviderID
			   ,pt.ProviderTypeID
			   ,pt.ProviderName
			   ,p.ProviderConfig
		  FROM  [ServiceTypeProviders] sp WITH(NOLOCK)
	INNER JOIN  [DeliveryProviders] p WITH(NOLOCK)
			ON  p.[ProviderID] = sp.[ProviderID]
	INNER JOIN  [DeliveryProviderTypes] pt WITH(NOLOCK)
		    ON  pt.[ProviderTypeID] = p.[ProviderTypeID]
	     WHERE  sp.[ServiceTypeID] = @ServiceTypeID AND pt.[ChannelID] = @ChannelID AND p.[CertificationTypeID] = @CertificationTypeID;

END
GO

COMMIT TRAN
GO
