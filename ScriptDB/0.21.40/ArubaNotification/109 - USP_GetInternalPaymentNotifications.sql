USE ArubaNotification
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_GetInternalPaymentNotifications')
	DROP PROCEDURE [dbo].USP_GetInternalPaymentNotifications
GO

CREATE PROCEDURE [dbo].USP_GetInternalPaymentNotifications
AS
BEGIN
	SELECT [InternalPaymentNotificationID]
		  ,[PaymentID]
		  ,[IsProcessing]
		  ,[MailSent]
		  ,[MailDate]   FROM [dbo].[InternalPaymentNotification]
END