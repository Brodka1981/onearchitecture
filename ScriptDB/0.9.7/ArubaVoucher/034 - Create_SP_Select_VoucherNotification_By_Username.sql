SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherNotification_By_Username')
	DROP PROCEDURE dbo.Select_VoucherNotification_By_Username
GO

CREATE PROCEDURE [dbo].Select_VoucherNotification_By_Username
  @CompanyCode  varchar(100), 
  @Username  varchar(100)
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
	WHERE CompanyCode = @CompanyCode
	  AND Username = @Username;

  END

GO

COMMIT