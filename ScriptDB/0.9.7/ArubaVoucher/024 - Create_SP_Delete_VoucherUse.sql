SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Delete_VoucherUse')
	DROP PROCEDURE dbo.Delete_VoucherUse
GO

CREATE PROCEDURE [dbo].Delete_VoucherUse 
  @ID uniqueidentifier
AS 
  BEGIN

   delete dbo.VoucherUse
   where ID = @ID

  END

GO
COMMIT