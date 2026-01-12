SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherCampaignByDescription')
	DROP PROCEDURE dbo.Select_VoucherCampaignByDescription
GO

CREATE PROCEDURE [dbo].Select_VoucherCampaignByDescription  
	@CompanyCode varchar(100),
	@Description nchar(100)
	
AS 
  BEGIN	
   
	SELECT  ID, Description, ExternalCode
	FROM dbo.VoucherCampaign   
	WHERE VoucherCampaign.CompanyCode = @CompanyCode AND VoucherCampaign.Description = @Description   
	
  END
GO

COMMIT