USE ArubaNotification
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_UnlockInternalPaymentNotification')
	DROP PROCEDURE [dbo].USP_UnlockInternalPaymentNotification
GO

CREATE PROCEDURE [dbo].USP_UnlockInternalPaymentNotification
	@InternalPaymentNotificationID int
AS
BEGIN
	UPDATE [dbo].[InternalPaymentNotification]
	SET IsProcessing = 0  WHERE InternalPaymentNotificationID=@InternalPaymentNotificationID
END