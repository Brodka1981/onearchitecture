SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Get_VoucherUsedOnUtc_Max')
	DROP PROCEDURE dbo.Get_VoucherUsedOnUtc_Max
GO

CREATE PROCEDURE [dbo].Get_VoucherUsedOnUtc_Max	 
AS 
  BEGIN	
   
	SELECT  top 1 UsedOnUtc
	  FROM [dbo].VoucherUse
	 order by UsedOnUtc desc

  END
GO

COMMIT