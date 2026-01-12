SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Insert_VoucherCompanyRule')
	DROP PROCEDURE dbo.Insert_VoucherCompanyRule
GO

CREATE PROCEDURE [dbo].[Insert_VoucherCompanyRule] 
  @VoucherID int,
  @CompanyCode nvarchar(100),
  @Allow bit,
  @ID int OUTPUT
AS 
  BEGIN

   INSERT dbo.VoucherCompanyRule(dbo.VoucherCompanyRule.VoucherID, dbo.VoucherCompanyRule.CompanyCode, dbo.VoucherCompanyRule.Allow)
     VALUES (@VoucherID, @CompanyCode, @Allow)

   SELECT @ID = scope_identity()

  END
GO

COMMIT