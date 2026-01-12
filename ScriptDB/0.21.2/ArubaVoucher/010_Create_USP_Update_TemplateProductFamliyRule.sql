USE ArubaVoucher
GO
/****** Object:  StoredProcedure USP_Update_TemplateProductFamilyRule  Script Date: 12/10/2015 09:39:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Update_TemplateProductFamilyRule')
   exec('CREATE PROCEDURE USP_Update_TemplateProductFamilyRule AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_Update_TemplateProductFamilyRule
	@TemplateProductFamilyRule INT,
	@ProductFamilyCode VARCHAR(100),
	@Allow BIT
AS 
  BEGIN
   
	UPDATE VoucherTemplateProductFamilyRule
	SET ProductFamilyCode = @ProductFamilyCode, Allow = @Allow
	WHERE ID = @TemplateProductFamilyRule
	
  END
