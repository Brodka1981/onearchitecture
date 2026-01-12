USE ArubaVoucher
GO
/****** Object:  StoredProcedure USP_Search_TemplateVoucher    Script Date: 12/10/2015 09:39:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Search_TemplateVoucher')
   exec('CREATE PROCEDURE USP_Search_TemplateVoucher AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_Search_TemplateVoucher
	@ProductFamiliyCodes VARCHAR(200),
	@CompanyCode VARCHAR(100),
	@TemplateValidityUtc DATETIME
AS 
  BEGIN	
   
   SELECT TOP 1 VT.VoucherID
   FROM VoucherTemplate VT
   INNER JOIN VoucherTemplateProductFamilyRule FR ON FR.TemplateID = VT.ID
   WHERE ProductFamilyCode IN (SELECT CAST(Item AS INT) FROM fn_SplitString(@ProductFamiliyCodes, ','))
   AND VT.CompanyCode = @CompanyCode
   AND @TemplateValidityUtc BETWEEN ValidityBeginUtc AND ValidityEndUtc
   AND VT.Deleted = 0
   
  END
