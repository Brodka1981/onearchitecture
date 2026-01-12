SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Insert_VoucherArticleRule')
	DROP PROCEDURE dbo.Insert_VoucherArticleRule
GO

CREATE PROCEDURE [dbo].[Insert_VoucherArticleRule] 
  @VoucherID int,
  @CompanyCode nvarchar(100),
  @ArticleCode nvarchar(100),
  @Allow bit,
  @ID int OUTPUT
AS 
  BEGIN

   INSERT dbo.VoucherArticleRule(dbo.VoucherArticleRule.VoucherID, dbo.VoucherArticleRule.CompanyCode, dbo.VoucherArticleRule.ArticleCode, dbo.VoucherArticleRule.Allow)
     VALUES (@VoucherID, @CompanyCode, @ArticleCode, @Allow)

   SELECT @ID = scope_identity()

  END
GO
COMMIT