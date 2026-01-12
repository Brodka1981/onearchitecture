USE [ArubaVoucher]
GO

/****** Object:  StoredProcedure [dbo].[Delete_VoucherArticleNotAllowed]    Script Date: 16/06/2016 10:12:02 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Delete_VoucherArticleNotAllowed]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[Delete_VoucherArticleNotAllowed] AS' 
END
GO



ALTER PROCEDURE [dbo].[Delete_VoucherArticleNotAllowed]
  @VoucherID int
AS 
  BEGIN

   delete dbo.VoucherArticleNotAllowed
   where VoucherID = @VoucherID

  END


GO


