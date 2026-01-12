SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Count_VoucherUseItems_GroupBy_Article')
	DROP PROCEDURE dbo.Count_VoucherUseItems_GroupBy_Article
GO

CREATE PROCEDURE [dbo].Count_VoucherUseItems_GroupBy_Article
	@UsedFromUtc datetime,
	@UsedToUtc datetime
AS 
  BEGIN	
   
	SELECT [dbo].VoucherUseItem.ArticleCode, count(*) [Count]
	  FROM [dbo].VoucherUse join  [dbo].VoucherUseItem
	  on [dbo].VoucherUse.ID = [dbo].VoucherUseItem.UseID
	 WHERE (@UsedFromUtc is null or UsedOnUtc >=  @UsedFromUtc)
	 and (@UsedToUtc is null or UsedOnUtc <= @UsedToUtc)
	 group by [dbo].VoucherUseItem.ArticleCode
	 

  END
GO

COMMIT