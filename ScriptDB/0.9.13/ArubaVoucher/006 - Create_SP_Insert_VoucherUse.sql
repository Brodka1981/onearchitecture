SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Insert_VoucherUse')
	DROP PROCEDURE dbo.Insert_VoucherUse
GO

CREATE PROCEDURE [dbo].[Insert_VoucherUse] 
  @ID uniqueidentifier,
  @VoucherID int,
  @VoucherVersion int,
  @CompanyCode nvarchar(100),
  @Username nvarchar(100),
  @SalesAreaCode nvarchar(100),
  @OrderCode nvarchar(100),
  @DiscountAmount decimal(9,2),
  @UsedOnUtc datetime
AS 
  BEGIN

   INSERT dbo.VoucherUse(
     dbo.VoucherUse.ID, 
     dbo.VoucherUse.VoucherID,
     dbo.VoucherUse.VoucherVersion, 
     dbo.VoucherUse.CompanyCode, 
     dbo.VoucherUse.Username, 
     dbo.VoucherUse.SalesAreaCode, 
     dbo.VoucherUse.OrderCode, 	   
     dbo.VoucherUse.DiscountAmount, 	
     dbo.VoucherUse.UsedOnUtc)
     VALUES (
      @ID, 
      @VoucherID, 
      @VoucherVersion,
      @CompanyCode, 
      @Username, 
      @SalesAreaCode, 
      @OrderCode, 
      @DiscountAmount,
      @UsedOnUtc)

  END

GO
COMMIT