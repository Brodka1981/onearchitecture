USE [ArubaCommSys]
GO


declare @ParentCategoryID int, @ProductCode varchar(50),@ProductCategoryID int ,@SellerSubjectID int,@VatRateID int, @Name varchar(128),@ProductCategoryCode varchar(50)

SELECT @SellerSubjectID = [SubjectId] FROM [CUST_Subjects] where Subjectcode = 'ARUBA'

SELECT @VatRateID= [VatRateID]  FROM [ArubaCommSys].[dbo].[COMM_VatRate] where [Rate] = 0.22



	DECLARE @TranName VARCHAR(20);  
SELECT @TranName = 'MyTransaction';  
  
BEGIN TRANSACTION @TranName; 
BEGIN TRY 


set @ProductCategoryCode = 'OS-RockyLinux'
if not EXISTS  ( select * from [COMM_ProductCategories]  where [ProductCategoryCode] = @ProductCategoryCode)
begin

SELECT @ParentCategoryID  = [ProductCategoryID] FROM [ArubaCommSys].[dbo].[COMM_ProductCategories]  where  ProductCategoryCode = 'OS-Linux' 

INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode]
           ,[Name]
           ,[ParentCategoryID]
           ,[SellerSubjectID])
     (
	 select @ProductCategoryCode,
				'Rocky Linux',
				@ParentCategoryID,
				@SellerSubjectID
	 )
end



set @Name = 'Rocky Linux'
set @ProductCode = 'OS6_22D'

if not EXISTS  ( select * from COMM_Products where ProductCode =@ProductCode)
begin
SELECT @ProductCategoryID = [ProductCategoryID] FROM [ArubaCommSys].[dbo].[COMM_ProductCategories]  where ProductCategoryCode= @ProductCategoryCode

INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
		   values
		   (
			@ProductCode,
			@Name,
			@VatRateID,
			@SellerSubjectID,
			@ProductCategoryID,
			@Name
		   )
end

set @Name = 'Rocky Linux 8'
update [COMM_Products]
set [Name] = @Name
where ProductCode =@ProductCode

set @Name = 'Ubuntu 22.04 LTS Server Edition 64bit'
set @ProductCode = 'OS7_22D'
set @ProductCategoryCode = 'OS-Ubuntu'
if not EXISTS  ( select * from COMM_Products where ProductCode =@ProductCode)
begin
SELECT @ProductCategoryID = [ProductCategoryID] FROM [ArubaCommSys].[dbo].[COMM_ProductCategories]  where ProductCategoryCode= @ProductCategoryCode

INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
		   values
		   (
			@ProductCode,
			@Name,
			@VatRateID,
			@SellerSubjectID,
			@ProductCategoryID,
			@Name
		   )
end


set @Name = 'SQL Server 2022 Web'
set @ProductCode = 'DB13_22D'
set @ProductCategoryCode = 'DB-MSSQL'
if not EXISTS  ( select * from COMM_Products where ProductCode =@ProductCode)
begin
SELECT @ProductCategoryID = [ProductCategoryID] FROM [ArubaCommSys].[dbo].[COMM_ProductCategories]  where ProductCategoryCode= @ProductCategoryCode

INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
		   values
		   (
			@ProductCode,
			@Name,
			@VatRateID,
			@SellerSubjectID,
			@ProductCategoryID,
			@Name
		   )
end

set @Name = 'SQL Server 2022 Standard'
set @ProductCode = 'DB14_22D'

if not EXISTS  ( select * from COMM_Products where ProductCode =@ProductCode)
begin

INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
		   values
		   (
			@ProductCode,
			@Name,
			@VatRateID,
			@SellerSubjectID,
			@ProductCategoryID,
			@Name
		   )
end



set @Name = 'SQL Server 2022 Enterprise'
set @ProductCode = 'DB15_22D'
if not EXISTS  ( select * from COMM_Products where ProductCode =@ProductCode)
begin

INSERT INTO [dbo].[COMM_Products]
           ([ProductCode]
           ,[Name]
           ,[VatRateID]
           ,[SellerSubjectID]
           ,[ProductCategoryID]
           ,[DisplayName])
		   values
		   (
			@ProductCode,
			@Name,
			@VatRateID,
			@SellerSubjectID,
			@ProductCategoryID,
			@Name
		   )
end




COMMIT TRANSACTION @TranName;  
END TRY  
BEGIN CATCH 

ROLLBACK TRANSACTION @TranName;  
declare @errornumm int,@erro_mess varchar(8000)
		   SELECT  @errornumm = ERROR_NUMBER(), @erro_mess = ERROR_MESSAGE()



	RAISERROR (@errornumm,-1,-1, @erro_mess);  
END CATCH 




