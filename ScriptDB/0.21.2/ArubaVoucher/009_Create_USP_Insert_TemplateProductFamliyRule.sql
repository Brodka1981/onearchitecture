USE ArubaVoucher
GO
/****** Object:  StoredProcedure USP_Insert_TemplateProductFamilyRule  Script Date: 12/10/2015 09:39:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Insert_TemplateProductFamilyRule')
   exec('CREATE PROCEDURE USP_Insert_TemplateProductFamilyRule AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_Insert_TemplateProductFamilyRule
	@TemplateID INT,
	@ProductFamilyCode VARCHAR(100),
	@Allow BIT,
	@TemplateProductFamilyRuleID INT OUTPUT
AS 
  BEGIN	
   
	INSERT INTO VoucherTemplateProductFamilyRule
           (TemplateID, ProductFamilyCode ,Allow)
    VALUES
           (@TemplateID,@ProductFamilyCode,@Allow)
		   
    SELECT @TemplateProductFamilyRuleID = Scope_Identity()
  END
