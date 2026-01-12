use ArubaCommSys

--Begin Transaction 

declare @CompanyId int = NULL
select @CompanyId = SubjectId from [CUST_Subjects] where [SubjectCode]='ARUBA'

declare @NewCategoryCode nvarchar(50) = 'BOXSTORAGE'

declare @InsertedRows int = 0;
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
--INSERIMENTO NUOVA CATEGORIA BOX STORAGE 'BOXSTORAGE'
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
print CHAR(13) + CHAR(13) 
print 'INSERIMENTO NUOVA CATEGORIA BOXSTORAGE ''' + @NewCategoryCode + ''''
print '---------------------------------------------------------------------'

declare @ProductCategoryIdAccessories int
select @ProductCategoryIdAccessories = ProductCategoryId from COMM_productCategories where productCategoryCode = 'ACCESSORIES'

if not exists(select 1 from COMM_ProductCategories where ProductCategoryCode = @NewCategoryCode)
begin

	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode],[Name],[ParentCategoryID],[SellerSubjectID])
		 VALUES
		   (@NewCategoryCode,'Box Storage',@ProductCategoryIdAccessories,@CompanyId)
	SELECT @InsertedRows=@@ROWCOUNT
end

if @InsertedRows > 0 
begin
	print 'inserita categoria ' + @NewCategoryCode
end
else
begin
	print 'nessuna operazione eseguita'
end

--Rollback