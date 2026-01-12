SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Insert_VoucherSalesAreaRule')
	DROP PROCEDURE dbo.Insert_VoucherSalesAreaRule
GO

CREATE PROCEDURE [dbo].[Insert_VoucherSalesAreaRule] 
  @VoucherID int,
  @CompanyCode nvarchar(100),
  @SalesAreaCode nvarchar(100),
  @Allow bit,
  @ID int OUTPUT
AS 
  BEGIN

   INSERT dbo.VoucherSalesAreaRule(dbo.VoucherSalesAreaRule.VoucherID, dbo.VoucherSalesAreaRule.CompanyCode, dbo.VoucherSalesAreaRule.SalesAreaCode, dbo.VoucherSalesAreaRule.Allow)
     VALUES (@VoucherID, @CompanyCode, @SalesAreaCode, @Allow)

   SELECT @ID = scope_identity()

  END
GO
COMMIT