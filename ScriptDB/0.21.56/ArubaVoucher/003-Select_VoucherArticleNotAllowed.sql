USE [ArubaVoucher]
GO

/****** Object:  StoredProcedure [dbo].[Select_VoucherArticleNotAllowed]    Script Date: 16/06/2016 10:14:16 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Select_VoucherArticleNotAllowed]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[Select_VoucherArticleNotAllowed] AS' 
END
GO



ALTER PROCEDURE [dbo].[Select_VoucherArticleNotAllowed]   
	@VoucherID int
AS 
  BEGIN	
   
	SELECT  ID, VoucherID, CompanyCode, ArticleCode, Allow
	FROM dbo.VoucherArticleNotAllowed
	WHERE VoucherArticleNotAllowed.VoucherID = @VoucherID    
   
  END


GO


