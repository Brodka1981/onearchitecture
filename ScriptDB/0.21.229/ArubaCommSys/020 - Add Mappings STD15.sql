USE [ArubaCommSys]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

declare @TechnorailId int = 3688
declare @ProductCode varchar(50) = 'STD1_5_16B'

declare @ProductId int 
select @ProductId = ProductId from COMM_Products where ProductCode = @ProductCode

if not exists(select 1 from COMM_ProductTechnorailSingleMappings where ProductId=@ProductId and TechnorailId = @TechnorailId and MappingTypeID = 1)
begin
	Insert into COMM_ProductTechnorailSingleMappings
		([MappingTypeID],[ProductID],[TechnorailID],[IDVarianteArticolo_Technorail])
	values
		(1, @ProductId, @TechnorailId, null)	  
end
go

select * from COMM_ProductTechnorailSingleMappings where TechnorailId = 3688