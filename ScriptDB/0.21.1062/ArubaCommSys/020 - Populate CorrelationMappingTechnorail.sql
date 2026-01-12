use ArubaCommSys

declare @ProductCode varchar(50)
declare @ProductId int
declare @ProductCategoryId int

set @ProductCode = 'BC20'
select @ProductId = ProductId, @ProductCategoryId = ProductCategoryId from COMM_Products where ProductCode = @ProductCode

insert into COMM_ProductTechnorailCorrelationMappings (MappingTypeID,ServerTypeProductID,ServiceClassProductID,ProductId,TechnorailID)
SELECT 1 MappingTypeID,
       p2.ProductId ServerTypeProductID,
	   p1.ProductId ServiceClassProductID,
	   @ProductId ProductId,
	   max(m.TechnorailID) TechnorailID	   
	FROM [dbo].[COMM_ProductTechnorailCorrelationMappings] AS m
        JOIN [dbo].[COMM_Products] AS p1 ON p1.ProductID = m.ServiceClassProductID
        JOIN [dbo].[COMM_Products] AS p2 ON p2.ProductID = m.ServerTypeProductID
        JOIN [dbo].[COMM_Products] AS p3 ON p3.ProductID = m.ProductID		
	WHERE m.MappingTypeID = 1
	and p3.ProductCategoryId = @ProductCategoryId
	and not exists (select 1 from COMM_ProductTechnorailCorrelationMappings where ServiceClassProductID = m.ServiceClassProductID and ServerTypeProductID = m.ServerTypeProductID and ProductID = @ProductId)
	group by p1.ProductId,p2.ProductId

set @ProductCode = 'BC21'
select @ProductId = ProductId, @ProductCategoryId = ProductCategoryId from COMM_Products where ProductCode = @ProductCode

insert into COMM_ProductTechnorailCorrelationMappings (MappingTypeID,ServerTypeProductID,ServiceClassProductID,ProductId,TechnorailID)
SELECT 1 MappingTypeID,
       p2.ProductId ServerTypeProductID,
	   p1.ProductId ServiceClassProductID,
	   @ProductId ProductId,
	   max(m.TechnorailID) TechnorailID	   
	FROM [dbo].[COMM_ProductTechnorailCorrelationMappings] AS m
        JOIN [dbo].[COMM_Products] AS p1 ON p1.ProductID = m.ServiceClassProductID
        JOIN [dbo].[COMM_Products] AS p2 ON p2.ProductID = m.ServerTypeProductID
        JOIN [dbo].[COMM_Products] AS p3 ON p3.ProductID = m.ProductID		
	WHERE m.MappingTypeID = 1
	and p3.ProductCategoryId = @ProductCategoryId
	and not exists (select 1 from COMM_ProductTechnorailCorrelationMappings where ServiceClassProductID = m.ServiceClassProductID and ServerTypeProductID = m.ServerTypeProductID and ProductID = @ProductId)
	group by p1.ProductId,p2.ProductId


set @ProductCode = 'BC22'
select @ProductId = ProductId, @ProductCategoryId = ProductCategoryId from COMM_Products where ProductCode = @ProductCode

insert into COMM_ProductTechnorailCorrelationMappings (MappingTypeID,ServerTypeProductID,ServiceClassProductID,ProductId,TechnorailID)
SELECT 1 MappingTypeID,
       p2.ProductId ServerTypeProductID,
	   p1.ProductId ServiceClassProductID,
	   @ProductId ProductId,
	   max(m.TechnorailID) TechnorailID	   
	FROM [dbo].[COMM_ProductTechnorailCorrelationMappings] AS m
        JOIN [dbo].[COMM_Products] AS p1 ON p1.ProductID = m.ServiceClassProductID
        JOIN [dbo].[COMM_Products] AS p2 ON p2.ProductID = m.ServerTypeProductID
        JOIN [dbo].[COMM_Products] AS p3 ON p3.ProductID = m.ProductID		
	WHERE m.MappingTypeID = 1
	and p3.ProductCategoryId = @ProductCategoryId
	and not exists (select 1 from COMM_ProductTechnorailCorrelationMappings where ServiceClassProductID = m.ServiceClassProductID and ServerTypeProductID = m.ServerTypeProductID and ProductID = @ProductId)
	group by p1.ProductId,p2.ProductId


set @ProductCode = 'BC23'
select @ProductId = ProductId, @ProductCategoryId = ProductCategoryId from COMM_Products where ProductCode = @ProductCode

insert into COMM_ProductTechnorailCorrelationMappings (MappingTypeID,ServerTypeProductID,ServiceClassProductID,ProductId,TechnorailID)
SELECT 1 MappingTypeID,
       p2.ProductId ServerTypeProductID,
	   p1.ProductId ServiceClassProductID,
	   @ProductId ProductId,
	   max(m.TechnorailID) TechnorailID	   
	FROM [dbo].[COMM_ProductTechnorailCorrelationMappings] AS m
        JOIN [dbo].[COMM_Products] AS p1 ON p1.ProductID = m.ServiceClassProductID
        JOIN [dbo].[COMM_Products] AS p2 ON p2.ProductID = m.ServerTypeProductID
        JOIN [dbo].[COMM_Products] AS p3 ON p3.ProductID = m.ProductID		
	WHERE m.MappingTypeID = 1
	and p3.ProductCategoryId = @ProductCategoryId
	and not exists (select 1 from COMM_ProductTechnorailCorrelationMappings where ServiceClassProductID = m.ServiceClassProductID and ServerTypeProductID = m.ServerTypeProductID and ProductID = @ProductId)
	group by p1.ProductId,p2.ProductId

set @ProductCode = 'BC24'
select @ProductId = ProductId, @ProductCategoryId = ProductCategoryId from COMM_Products where ProductCode = @ProductCode

insert into COMM_ProductTechnorailCorrelationMappings (MappingTypeID,ServerTypeProductID,ServiceClassProductID,ProductId,TechnorailID)
SELECT 1 MappingTypeID,
       p2.ProductId ServerTypeProductID,
	   p1.ProductId ServiceClassProductID,
	   @ProductId ProductId,
	   max(m.TechnorailID) TechnorailID	   
	FROM [dbo].[COMM_ProductTechnorailCorrelationMappings] AS m
        JOIN [dbo].[COMM_Products] AS p1 ON p1.ProductID = m.ServiceClassProductID
        JOIN [dbo].[COMM_Products] AS p2 ON p2.ProductID = m.ServerTypeProductID
        JOIN [dbo].[COMM_Products] AS p3 ON p3.ProductID = m.ProductID		
	WHERE m.MappingTypeID = 1
	and p3.ProductCategoryId = @ProductCategoryId
	and not exists (select 1 from COMM_ProductTechnorailCorrelationMappings where ServiceClassProductID = m.ServiceClassProductID and ServerTypeProductID = m.ServerTypeProductID and ProductID = @ProductId)
	group by p1.ProductId,p2.ProductId


set @ProductCode = 'BF20'
select @ProductId = ProductId, @ProductCategoryId = ProductCategoryId from COMM_Products where ProductCode = @ProductCode

insert into COMM_ProductTechnorailCorrelationMappings (MappingTypeID,ServerTypeProductID,ServiceClassProductID,ProductId,TechnorailID)
SELECT 1 MappingTypeID,
       p2.ProductId ServerTypeProductID,
	   p1.ProductId ServiceClassProductID,
	   @ProductId ProductId,
	   max(m.TechnorailID) TechnorailID	   
	FROM [dbo].[COMM_ProductTechnorailCorrelationMappings] AS m
        JOIN [dbo].[COMM_Products] AS p1 ON p1.ProductID = m.ServiceClassProductID
        JOIN [dbo].[COMM_Products] AS p2 ON p2.ProductID = m.ServerTypeProductID
        JOIN [dbo].[COMM_Products] AS p3 ON p3.ProductID = m.ProductID		
	WHERE m.MappingTypeID = 1
	and p3.ProductCategoryId = @ProductCategoryId
	and not exists (select 1 from COMM_ProductTechnorailCorrelationMappings where ServiceClassProductID = m.ServiceClassProductID and ServerTypeProductID = m.ServerTypeProductID and ProductID = @ProductId)
	group by p1.ProductId,p2.ProductId


set @ProductCode = 'BF21'
select @ProductId = ProductId, @ProductCategoryId = ProductCategoryId from COMM_Products where ProductCode = @ProductCode

insert into COMM_ProductTechnorailCorrelationMappings (MappingTypeID,ServerTypeProductID,ServiceClassProductID,ProductId,TechnorailID)
SELECT 1 MappingTypeID,
       p2.ProductId ServerTypeProductID,
	   p1.ProductId ServiceClassProductID,
	   @ProductId ProductId,
	   max(m.TechnorailID) TechnorailID	   
	FROM [dbo].[COMM_ProductTechnorailCorrelationMappings] AS m
        JOIN [dbo].[COMM_Products] AS p1 ON p1.ProductID = m.ServiceClassProductID
        JOIN [dbo].[COMM_Products] AS p2 ON p2.ProductID = m.ServerTypeProductID
        JOIN [dbo].[COMM_Products] AS p3 ON p3.ProductID = m.ProductID		
	WHERE m.MappingTypeID = 1
	and p3.ProductCategoryId = @ProductCategoryId
	and not exists (select 1 from COMM_ProductTechnorailCorrelationMappings where ServiceClassProductID = m.ServiceClassProductID and ServerTypeProductID = m.ServerTypeProductID and ProductID = @ProductId)
	group by p1.ProductId,p2.ProductId


set @ProductCode = 'BF22'
select @ProductId = ProductId, @ProductCategoryId = ProductCategoryId from COMM_Products where ProductCode = @ProductCode

insert into COMM_ProductTechnorailCorrelationMappings (MappingTypeID,ServerTypeProductID,ServiceClassProductID,ProductId,TechnorailID)
SELECT 1 MappingTypeID,
       p2.ProductId ServerTypeProductID,
	   p1.ProductId ServiceClassProductID,
	   @ProductId ProductId,
	   max(m.TechnorailID) TechnorailID	   
	FROM [dbo].[COMM_ProductTechnorailCorrelationMappings] AS m
        JOIN [dbo].[COMM_Products] AS p1 ON p1.ProductID = m.ServiceClassProductID
        JOIN [dbo].[COMM_Products] AS p2 ON p2.ProductID = m.ServerTypeProductID
        JOIN [dbo].[COMM_Products] AS p3 ON p3.ProductID = m.ProductID		
	WHERE m.MappingTypeID = 1
	and p3.ProductCategoryId = @ProductCategoryId
	and not exists (select 1 from COMM_ProductTechnorailCorrelationMappings where ServiceClassProductID = m.ServiceClassProductID and ServerTypeProductID = m.ServerTypeProductID and ProductID = @ProductId)
	group by p1.ProductId,p2.ProductId