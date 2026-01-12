SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetDeliveryProvidersBase')
	DROP PROCEDURE [dbo].[USP_Notifications_GetDeliveryProvidersBase]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetDeliveryProvidersBase]
AS
BEGIN

	SELECT [ProviderID], [ProviderTypeID], [Description], [CertificationTypeID]
	  FROM [DeliveryProviders]

END
GO

COMMIT TRAN
GO
