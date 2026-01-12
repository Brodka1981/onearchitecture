USE [ArubaCommSys]
GO
declare @MappingTypeID int = 1, @ProductCode varchar(50),@TechnorailID int, @ProductID int

	DECLARE @TranName VARCHAR(20);  
SELECT @TranName = 'MyTransaction';  
  
BEGIN TRANSACTION @TranName; 
BEGIN TRY 



set @ProductCode = 'OS6_22D' --Rocky Linux
set @TechnorailID = 6345

select @ProductID = ProductID from COMM_Products where ProductCode =@ProductCode
if not @ProductID is null and not EXISTS  ( select * from COMM_ProductTechnorailSingleMappings  where ProductID = @ProductID and MappingTypeID = @MappingTypeID and TechnorailID = @TechnorailID)
begin
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           (MappingTypeID
           ,ProductID
           ,TechnorailID
           ,IDVarianteArticolo_Technorail
           )values (
			@MappingTypeID,@ProductID,@TechnorailID,null )
end


set @ProductCode = 'OS7_22D' --Ubuntu 22.04 LTS Server Edition 64bit
set @TechnorailID = 6346

select @ProductID = ProductID from COMM_Products where ProductCode =@ProductCode
if not @ProductID is null and  not EXISTS  ( select * from COMM_ProductTechnorailSingleMappings  where ProductID = @ProductID and MappingTypeID = @MappingTypeID and TechnorailID = @TechnorailID)
begin
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           (MappingTypeID
           ,ProductID
           ,TechnorailID
           ,IDVarianteArticolo_Technorail
           )values (
			@MappingTypeID,@ProductID,@TechnorailID,null )
end


set @ProductCode = 'DB13_22D' --SQL Server 2022 Web
set @TechnorailID = 6347

select @ProductID = ProductID from COMM_Products where ProductCode =@ProductCode
if not @ProductID is null and  not EXISTS  ( select * from COMM_ProductTechnorailSingleMappings  where ProductID = @ProductID and MappingTypeID = @MappingTypeID and TechnorailID = @TechnorailID)
begin
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           (MappingTypeID
           ,ProductID
           ,TechnorailID
           ,IDVarianteArticolo_Technorail
           )values (
			@MappingTypeID,@ProductID,@TechnorailID,null )
end

set @ProductCode = 'DB14_22D' --SQL Server 2022 Standard
set @TechnorailID = 6348

select @ProductID = ProductID from COMM_Products where ProductCode =@ProductCode
if not @ProductID is null and  not EXISTS  ( select * from COMM_ProductTechnorailSingleMappings  where ProductID = @ProductID and MappingTypeID = @MappingTypeID and TechnorailID = @TechnorailID)
begin
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           (MappingTypeID
           ,ProductID
           ,TechnorailID
           ,IDVarianteArticolo_Technorail
           )values (
			@MappingTypeID,@ProductID,@TechnorailID,null )
end



set @ProductCode = 'DB15_22D' --SQL Server 2022 Enterprise
set @TechnorailID = 6349

select @ProductID = ProductID from COMM_Products where ProductCode =@ProductCode
if not @ProductID is null and not EXISTS  ( select * from COMM_ProductTechnorailSingleMappings  where ProductID = @ProductID and MappingTypeID = @MappingTypeID and TechnorailID = @TechnorailID)
begin
INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappings]
           (MappingTypeID
           ,ProductID
           ,TechnorailID
           ,IDVarianteArticolo_Technorail
           )values (
			@MappingTypeID,@ProductID,@TechnorailID,null )
end




COMMIT TRANSACTION @TranName;  
END TRY  
BEGIN CATCH 

ROLLBACK TRANSACTION @TranName;  
declare @errornumm int,@erro_mess varchar(8000)
		   SELECT  @errornumm = ERROR_NUMBER(), @erro_mess = ERROR_MESSAGE()



	RAISERROR (@errornumm,-1,-1, @erro_mess);  
END CATCH 