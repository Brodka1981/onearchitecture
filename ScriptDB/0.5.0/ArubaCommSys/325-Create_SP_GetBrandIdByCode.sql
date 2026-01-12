SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBrandIdByCode')
    DROP PROCEDURE dbo.[GetBrandIdByCode]
GO

Create PROCEDURE [dbo].[GetBrandIdByCode]
	@BrandCode varchar(50)
AS
BEGIN
	
	SELECT BrandId
	FROM COMM_Brands 
	where BrandCode = @BrandCode


END




GO
COMMIT
GO
