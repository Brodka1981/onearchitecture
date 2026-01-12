USE [ArubaVoucher]
GO

/****** Object:  StoredProcedure [dbo].[Insert_VoucherMetadataRule]    Script Date: 11/04/2016 16:21:18 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Insert_VoucherMetadataRule]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[Insert_VoucherMetadataRule] AS' 
END
GO



ALTER PROCEDURE [dbo].[Insert_VoucherMetadataRule] 
  @VoucherID int,
  @CompanyCode  nvarchar(100),
  @MetadataCode nvarchar(100),
  @Allow bit,
  @ID int OUTPUT
AS 
  BEGIN

    INSERT dbo.VoucherMetadataRule(dbo.VoucherMetadataRule.VoucherID, dbo.VoucherMetadataRule.CompanyCode, dbo.VoucherMetadataRule.MetadataCode, dbo.VoucherMetadataRule.Allow)
    VALUES (@VoucherID,@CompanyCode, @MetadataCode, @Allow)

	SELECT @ID = scope_identity()

  END


GO


