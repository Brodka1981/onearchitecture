USE ArubaNotification
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_DeleteInternalPaymentNotification')
	DROP PROCEDURE [dbo].USP_DeleteInternalPaymentNotification
GO

CREATE PROCEDURE [dbo].USP_DeleteInternalPaymentNotification
	@InternalPaymentNotificationID int
AS
BEGIN
	DELETE FROM [dbo].[InternalPaymentNotification]
    WHERE InternalPaymentNotificationID=@InternalPaymentNotificationID
END