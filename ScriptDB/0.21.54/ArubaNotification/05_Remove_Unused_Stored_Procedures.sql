USE [ArubaNotification]

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetDeliveryData')
	DROP PROCEDURE [dbo].USP_Infrastructure_GetDeliveryData
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetDeliveryDataDetails')
	DROP PROCEDURE [dbo].USP_Infrastructure_GetDeliveryDataDetails
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetDeliveryDataSummary')
	DROP PROCEDURE [dbo].USP_Infrastructure_GetDeliveryDataSummary
GO

