USE ArubaVoucher
GO
/****** Object:  StoredProcedure USP_Select_Template  Script Date: 12/10/2015 09:39:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Select_Template')
   exec('CREATE PROCEDURE USP_Select_Template AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_Select_Template
	@TemplateID INT,
	@CompanyCode VARCHAR(100)
AS 
  BEGIN	
   
	SELECT ID, VoucherID, Description, ValidityBeginUtc, ValidityEndUtc, Deleted, DeletedBy, DeletedOnUtc
	FROM VoucherTemplate
	WHERE ID = @TemplateID
	AND CompanyCode = @CompanyCode
	
  END
