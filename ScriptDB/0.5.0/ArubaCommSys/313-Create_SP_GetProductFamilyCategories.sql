SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductFamilyCategories')
    DROP PROCEDURE dbo.[GetProductFamilyCategories]
GO

CREATE procedure [dbo].[GetProductFamilyCategories]			
	@CompanyID int,
	@CategoryCode varchar(50) = null,
	@IsSecondary bit = null
AS
	
Begin	
	
	 declare @CategoryID int
	
	if @CategoryCode <> null 
		select @CategoryID = ProductCategoryID from dbo.COMM_ProductCategories where   ProductCategoryCode = @CategoryCode and SellerSubjectID = @CompanyID
	
	Select  * from dbo.COMM_ProductFamilyCategory 
	where  (@CategoryID is null or  ProductCategoryID = @CategoryID)
	and ( @IsSecondary is null or IsSecondary = @IsSecondary)
	
end



GO
COMMIT
GO
