SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Insert_VoucherLoginRule')
	DROP PROCEDURE dbo.Insert_VoucherLoginRule
GO

CREATE PROCEDURE [dbo].[Insert_VoucherLoginRule] 
  @VoucherID int,
  @CompanyCode nvarchar(100),
  @Username nvarchar(100),
  @Allow bit,
  @ID int OUTPUT
AS 
  BEGIN

   INSERT dbo.VoucherLoginRule(VoucherID, CompanyCode, Username, Allow)
     VALUES (@VoucherID, @CompanyCode, @Username, @Allow)

   SELECT @ID = scope_identity()

  END
GO



GO
COMMIT