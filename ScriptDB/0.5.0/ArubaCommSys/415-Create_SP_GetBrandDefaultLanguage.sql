SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBrandDefaultLanguage')
    DROP PROCEDURE dbo.[GetBrandDefaultLanguage]
GO

CREATE procedure [dbo].[GetBrandDefaultLanguage]
	@BrandCode varchar(50)
AS
BEGIN

		SELECT	DefaultLanguage
		FROM	COMM_Brands as brands
		WHERE	brands.BrandId = @BrandCode	
END




GO
COMMIT
GO
