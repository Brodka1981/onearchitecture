SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherArticleRule')
	DROP PROCEDURE dbo.Select_VoucherArticleRule
GO

CREATE PROCEDURE [dbo].Select_VoucherArticleRule   
	@VoucherID int
AS 
  BEGIN	
   
	SELECT  ID, VoucherID, CompanyCode, ArticleCode, Allow
	FROM dbo.VoucherArticleRule   
	WHERE VoucherArticleRule.VoucherID = @VoucherID    
   
  END
GO

COMMIT