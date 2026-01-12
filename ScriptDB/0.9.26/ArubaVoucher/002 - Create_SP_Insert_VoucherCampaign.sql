SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Insert_VoucherCampaign')
	DROP PROCEDURE dbo.Insert_VoucherCampaign
GO

CREATE PROCEDURE [dbo].[Insert_VoucherCampaign] 
  @CompanyCode nvarchar(100),
  @Description nvarchar(100),
  @ExternalCode nvarchar(100),
  @ID int OUTPUT
AS 
  BEGIN

   INSERT dbo.VoucherCampaign(
	dbo.VoucherCampaign.CompanyCode,
     dbo.VoucherCampaign.Description,
     dbo.VoucherCampaign.ExternalCode)
     VALUES (
     @CompanyCode,
      @Description,
      @ExternalCode)
	SELECT @ID = scope_identity()
  END
GO



GO
COMMIT