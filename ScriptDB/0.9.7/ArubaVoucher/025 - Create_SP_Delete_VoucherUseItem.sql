SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Delete_VoucherUseItem')
	DROP PROCEDURE dbo.Delete_VoucherUseItem
GO

CREATE PROCEDURE [dbo].[Delete_VoucherUseItem] 
  @ID uniqueidentifier,
  @UseID uniqueidentifier 
AS 
  BEGIN

   delete dbo.VoucherUseItem
   where ( @ID is not null and ID = @ID)
   and ( @UseID is not null and UseID = @UseID)
   
  END

GO
COMMIT