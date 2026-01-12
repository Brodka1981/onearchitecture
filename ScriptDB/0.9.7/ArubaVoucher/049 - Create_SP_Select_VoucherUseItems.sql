SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherUseItems')
	DROP PROCEDURE dbo.Select_VoucherUseItems
GO

CREATE PROCEDURE [dbo].Select_VoucherUseItems  
	@UseID char(36)
AS 
  BEGIN	
   
	SELECT *
	  FROM [dbo].VoucherUseItem
	 WHERE UseID = @UseID

  END
GO

COMMIT