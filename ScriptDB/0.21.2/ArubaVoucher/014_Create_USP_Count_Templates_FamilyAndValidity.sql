USE ArubaVoucher
GO
/****** Object:  StoredProcedure USP_Count_Templates_FamilyAndValidity  Script Date: 16/10/2015 18:16:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Count_Templates_FamilyAndValidity')
   exec('CREATE PROCEDURE USP_Count_Templates_FamilyAndValidity AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_Count_Templates_FamilyAndValidity
	@TemplateID INT = NULL,
	@FamilyCode VARCHAR(100),
	@ValidityBeginUtc DATETIME,
	@ValidityEndUtc DATETIME

AS 
  BEGIN	
   
-- if ( dataBeginTemplate >= getTemplateResult.DataEnd || dataEndTemplate <= getTemplateResult.DataBegin ) ---> OK
	SELECT Count(vt.ID) AS CountTemplates FROM voucherTemplate vt
		INNER JOIN VoucherTemplateProductFamilyRule f ON vt.ID = f.TemplateID
		WHERE f.ProductFamilyCode IN (SELECT CAST(Item AS INT) FROM fn_SplitString(@FamilyCode, ','))
			AND NOT ( @ValidityBeginUtc >= vt.ValidityEndUtc OR @ValidityEndUtc <= vt.ValidityBeginUtc )
			AND vt.Deleted = 0
			AND ( vt.ID <> @TemplateID OR @TemplateID IS NULL )
  END


