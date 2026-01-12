SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBrandCodeById')
    DROP PROCEDURE dbo.[GetBrandCodeById]
GO

CREATE PROCEDURE [dbo].[GetBrandCodeById]
	@BrandId int
AS
BEGIN
	
	SELECT BrandCode
	FROM COMM_Brands 
	where BrandId = @BrandId

END




GO
COMMIT
GO
