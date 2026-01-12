USE ArubaVoucher
GO
/****** Object:  StoredProcedure USP_Delete_TemplateProductFamilyRule  Script Date: 12/10/2015 09:39:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Delete_TemplateProductFamilyRule')
   exec('CREATE PROCEDURE USP_Delete_TemplateProductFamilyRule AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_Delete_TemplateProductFamilyRule
	@TemplateID INT
AS 
  BEGIN   
	DELETE FROM VoucherTemplateProductFamilyRule WHERE TemplateID = @TemplateID
  END
