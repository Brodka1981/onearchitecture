SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Update_VoucherNotification')
	DROP PROCEDURE dbo.Update_VoucherNotification
GO

CREATE PROCEDURE [dbo].Update_VoucherNotification
  @ID uniqueidentifier,
  @NotificationMessage varchar(100),
  @NotificationStatusID int,
  @NotificationOnUtc datetime
AS 
  BEGIN

 		update dbo.VoucherNotification
		set 
			NotificationMessage = @NotificationMessage,
			NotificationStatusID = @NotificationStatusID,
			NotificationOnUtc = @NotificationOnUtc
		where ID = @ID;

  END

GO

COMMIT