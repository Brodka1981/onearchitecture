SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Insert_VoucherValidityRangeRule')
	DROP PROCEDURE dbo.Insert_VoucherValidityRangeRule
GO

CREATE PROCEDURE [dbo].[Insert_VoucherValidityRangeRule] 
  @VoucherID int,
  @ValidityBeginUtc datetime,
  @ValidityEndUtc datetime,
  @Allow bit,
  @ID int OUTPUT
AS 
  BEGIN

   INSERT dbo.VoucherValidityRangeRule(dbo.VoucherValidityRangeRule.VoucherID, dbo.VoucherValidityRangeRule.ValidityBeginUtc, dbo.VoucherValidityRangeRule.ValidityEndUtc, dbo.VoucherValidityRangeRule.Allow)
     VALUES (@VoucherID, @ValidityBeginUtc, @ValidityEndUtc, @Allow)

   SELECT @ID = scope_identity()

  END
GO



GO
COMMIT