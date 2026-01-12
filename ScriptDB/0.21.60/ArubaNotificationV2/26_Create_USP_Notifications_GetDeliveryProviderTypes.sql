SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetDeliveryProviderTypes')
	DROP PROCEDURE [dbo].[USP_Notifications_GetDeliveryProviderTypes]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetDeliveryProviderTypes]
AS
BEGIN

	SELECT [ProviderTypeID], [ChannelID], [ProviderName]
	  FROM [DeliveryProviderTypes]

END
GO

COMMIT TRAN
GO
