USE [ArubaVoucher]
GO

/****** Object:  StoredProcedure [dbo].[Select_VoucherLoginRule]    Script Date: 16/03/2016 09:36:52 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Select_VoucherMetadataRule]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[Select_VoucherMetadataRule] AS' 
END
GO


ALTER PROCEDURE [dbo].[Select_VoucherMetadataRule]   
	@VoucherID int
AS 
  BEGIN	
   
	SELECT  ID, VoucherID, CompanyCode, MetadataCode, Allow
	FROM  VoucherMetadataRule
	WHERE VoucherMetadataRule.VoucherID = @VoucherID    
   
  END

GO


