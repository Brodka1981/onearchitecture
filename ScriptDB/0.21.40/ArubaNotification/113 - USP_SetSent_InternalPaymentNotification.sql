USE ArubaNotification
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_SetSent_InternalPaymentNotification')
	DROP PROCEDURE [dbo].USP_SetSent_InternalPaymentNotification
GO

CREATE PROCEDURE [dbo].USP_SetSent_InternalPaymentNotification
	@InternalPaymentNotificationID int
AS
BEGIN
	UPDATE [dbo].[InternalPaymentNotification]
	set MailSent=1, IsProcessing = 0 , MailDate=getdate()    WHERE InternalPaymentNotificationID=@InternalPaymentNotificationID
END