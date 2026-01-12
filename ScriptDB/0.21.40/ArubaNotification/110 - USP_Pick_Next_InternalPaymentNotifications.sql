USE ArubaNotification
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Pick_Next_InternalPaymentNotifications')
	DROP PROCEDURE [dbo].USP_Pick_Next_InternalPaymentNotifications
GO

CREATE  proc [dbo].[USP_Pick_Next_InternalPaymentNotifications]  as
	
	begin tran
	
	declare 
		@InternalPaymentNotificationID int
	
	select	top 1 
	@InternalPaymentNotificationID = InternalPaymentNotificationID
	from	InternalPaymentNotification with(updlock, readpast)
	where MailSent=0 and isnull(IsProcessing, 0) = 0
	order by InternalPaymentNotificationID
	
	update InternalPaymentNotification set
		IsProcessing = 1
	where	InternalPaymentNotificationID = @InternalPaymentNotificationID
	
	SELECT [InternalPaymentNotificationID]
		  ,[PaymentID]
		  ,[IsProcessing]
		  ,[MailSent]
		  ,[MailDate]  
	FROM   [InternalPaymentNotification]
	where	InternalPaymentNotificationID = @InternalPaymentNotificationID
	
	commit
