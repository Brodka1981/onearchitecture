SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherCampaigns')
	DROP PROCEDURE dbo.Select_VoucherCampaigns
GO

CREATE PROCEDURE [dbo].Select_VoucherCampaigns   
	@CompanyCode varchar(100)
	
AS 
  BEGIN	
   
	SELECT  ID, Description, ExternalCode
	FROM dbo.VoucherCampaign   
	WHERE VoucherCampaign.CompanyCode = @CompanyCode    
	
  END
GO

COMMIT