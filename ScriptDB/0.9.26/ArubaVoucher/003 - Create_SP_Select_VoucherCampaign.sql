SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherCampaign')
	DROP PROCEDURE dbo.Select_VoucherCampaign
GO

CREATE PROCEDURE [dbo].Select_VoucherCampaign  
	@CampaignID int
	
AS 
  BEGIN	
   
	SELECT  ID, Description, ExternalCode
	FROM dbo.VoucherCampaign   
	WHERE VoucherCampaign.ID = @CampaignID   
	
  END
GO

COMMIT