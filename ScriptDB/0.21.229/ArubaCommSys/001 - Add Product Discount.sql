USE [ArubaCommSys]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

declare @TechnorailId int = 3255
declare @ProductCode varchar(50) = 'SD_DISCOUNT'
declare @ProductName nvarchar(128) = 'Dedicated Server Discount'
declare @ProductcategoryCode varchar(50) = 'DED-SRV'

declare @ProductId int 
select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode

declare @ProductCategoryId int 
select @ProductCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = @ProductcategoryCode

declare @CompanyId int 
select @CompanyId = SubjectId from CUST_Subjects where SubjectCode='ARUBA'

if @ProductId is null
begin
		
	INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
     VALUES
           (@ProductCode
           ,@ProductName
           ,1
           ,@CompanyId
           ,@ProductCategoryId
           ,@ProductName)

	set @ProductId = SCOPE_IDENTITY()
end

if not exists(select 1 from COMM_ProductTechnorailSingleMappings where ProductId=@ProductId and TechnorailId = @TechnorailId and MappingTypeID = 1)
begin
	Insert into COMM_ProductTechnorailSingleMappings
		([MappingTypeID],[ProductID],[TechnorailID],[IDVarianteArticolo_Technorail])
	values
		(1, @ProductId, @TechnorailId, null)	  
end
go
