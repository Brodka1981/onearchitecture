SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductBrandOrderIndex')
    DROP PROCEDURE dbo.[GetProductBrandOrderIndex]
GO

CREATE procedure [dbo].[GetProductBrandOrderIndex]
	@BrandCode varchar(64)
as
Begin
	declare @BrandID as int
	select @BrandID=max(BrandID)
	  from COMM_Brands  
	 where UPPER(BrandCode)=UPPER(@BrandCode)
	 
	select ProductID, [Index] 
	from COMM_ProductBrandOrderIndex
	Where BrandID = @BrandID

End




GO
COMMIT
GO
