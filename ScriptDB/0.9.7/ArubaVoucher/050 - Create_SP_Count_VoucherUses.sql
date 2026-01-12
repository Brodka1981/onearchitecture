SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Count_VoucherUses')
	DROP PROCEDURE dbo.Count_VoucherUses
GO

CREATE PROCEDURE [dbo].Count_VoucherUses  
	@UsedFromUtc datetime,
	@UsedToUtc datetime
AS 
  BEGIN	
   
	SELECT count(*) [Count]
	  FROM [dbo].VoucherUse
	 WHERE (@UsedFromUtc is null or UsedOnUtc >=  @UsedFromUtc)
	 and  (@UsedToUtc is null or  UsedOnUtc <= @UsedToUtc)

  END
GO

COMMIT