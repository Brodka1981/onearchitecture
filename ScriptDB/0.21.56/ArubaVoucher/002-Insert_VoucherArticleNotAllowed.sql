USE [ArubaVoucher]
GO

/****** Object:  StoredProcedure [dbo].[Insert_VoucherArticleNotAllowed]    Script Date: 16/06/2016 10:13:07 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Insert_VoucherArticleNotAllowed]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[Insert_VoucherArticleNotAllowed] AS' 
END
GO



ALTER PROCEDURE [dbo].[Insert_VoucherArticleNotAllowed] 
  @VoucherID int,
  @CompanyCode nvarchar(100),
  @ArticleCode nvarchar(100),
  @Allow bit,
  @ID int OUTPUT
AS 
  BEGIN

     INSERT dbo.VoucherArticleNotAllowed(VoucherID, CompanyCode, ArticleCode, Allow)
     VALUES (@VoucherID, @CompanyCode, @ArticleCode, @Allow)

   SELECT @ID = scope_identity()

  END


GO


