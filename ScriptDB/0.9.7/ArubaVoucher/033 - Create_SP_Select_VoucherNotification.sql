SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherNotification')
	DROP PROCEDURE dbo.Select_VoucherNotification
GO

CREATE PROCEDURE [dbo].Select_VoucherNotification
  @VoucherID int
AS 
  BEGIN

	SELECT 
		ID,
		VoucherID,
		CompanyCode,
		Username,
		ExternalCode,
		NotificationMessage,
		NotificationStatusID,
		NotificationOnUtc,
		UserEmail,
		CreatedOnUtc,
		CreatedBy		
	FROM dbo.VoucherNotification
	WHERE VoucherID = @VoucherID;

  END

GO

COMMIT