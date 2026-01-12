SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Insert_VoucherProductFamilyRule')
	DROP PROCEDURE dbo.Insert_VoucherProductFamilyRule
GO

CREATE PROCEDURE [dbo].[Insert_VoucherProductFamilyRule] 
  @VoucherID int,
  @CompanyCode nvarchar(100),
  @ProductFamilyCode nvarchar(100),
  @Allow bit,
  @ID int OUTPUT
AS 
  BEGIN

   INSERT dbo.VoucherProductFamilyRule(dbo.VoucherProductTypeRule.VoucherID, dbo.VoucherProductTypeRule.CompanyCode, dbo.VoucherProductTypeRule.ProductFamilyCode, dbo.VoucherProductTypeRule.Allow)
     VALUES (@VoucherID, @CompanyCode, @ProductFamilyCode, @Allow)

   SELECT @ID = scope_identity()

  END
GO
COMMIT