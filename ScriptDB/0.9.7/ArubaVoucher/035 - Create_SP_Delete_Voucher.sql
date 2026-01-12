SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Delete_Voucher')
	DROP PROCEDURE dbo.Delete_Voucher
GO

CREATE PROCEDURE [dbo].Delete_Voucher
  @ID int,
  @DeletedOnUtc datetime,
  @DeletedBy varchar(100)
AS 
  BEGIN

   update dbo.Voucher
   set Deleted = 1,
   DeletedOnUtc = @DeletedOnUtc,
   DeletedBy = @DeletedBy
   where ID = @ID

  END

GO
COMMIT