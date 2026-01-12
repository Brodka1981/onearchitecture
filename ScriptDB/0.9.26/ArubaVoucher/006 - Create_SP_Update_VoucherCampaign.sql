SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Update_VoucherCampaign')
	DROP PROCEDURE dbo.Update_VoucherCampaign
GO

CREATE PROCEDURE [dbo].[Update_VoucherCampaign] 
  @ID int,
  @Description nvarchar(100),
  @ExternalCode nvarchar(100)
  
AS 
  BEGIN

   Update dbo.VoucherCampaign
   SET Description = @Description, ExternalCode = @ExternalCode
   where ID = @ID
  END
GO



GO
COMMIT