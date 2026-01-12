SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Insert_VoucherNotification')
	DROP PROCEDURE dbo.Insert_VoucherNotification
GO

CREATE PROCEDURE [dbo].Insert_VoucherNotification
  @ID uniqueidentifier,
  @VoucherID int,
  @CompanyCode  varchar(100), 
  @Username  varchar(100), 
  @ExternalCode varchar(100),
  @NotificationMessage varchar(100),
  @NotificationStatusID int,
  @NotificationOnUtc varchar(100),
  @UserEmail varchar(100),
  @CreatedOnUtc datetime, 
  @CreatedBy varchar(100)
AS 
  BEGIN

	INSERT dbo.VoucherNotification(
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
	)
	VALUES (
		@ID,
		@VoucherID,
		@CompanyCode,
		@Username,
		@ExternalCode,
		@NotificationMessage,
		@NotificationStatusID,
		@NotificationOnUtc,
		@UserEmail,
		@CreatedOnUtc,
		@CreatedBy
	);

  END

GO

COMMIT