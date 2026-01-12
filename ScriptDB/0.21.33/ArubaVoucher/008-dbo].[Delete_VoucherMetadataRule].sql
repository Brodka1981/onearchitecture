USE [ArubaVoucher]
GO

/****** Object:  StoredProcedure [dbo].[Delete_VoucherPurchaseTypeRule]    Script Date: 16/03/2016 10:17:02 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Delete_VoucherMetadataRule]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[Delete_VoucherMetadataRule] AS' 
END
GO


ALTER PROCEDURE [dbo].[Delete_VoucherMetadataRule]
  @VoucherID int
AS 
  BEGIN

   delete dbo.VoucherMetadataRule
   where VoucherID = @VoucherID

  END

GO


