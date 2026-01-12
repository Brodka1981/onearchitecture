use ArubaCommSys

--Begin Transaction 

declare @BrandId int = NULL
declare @CompanyId int = NULL

select @BrandId = BrandId from COMM_Brands where BrandCode='Aruba'
select @CompanyId = SubjectId from [CUST_Subjects] where [SubjectCode]='ARUBA'

declare @NewOSCategoryCode nvarchar(50) = 'OS-Proxmox'

declare @InsertedRows int = 0;
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
--INSERIMENTO NUOVA CATEGORIA SERVER 'VRTDSRV'
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
print CHAR(13) + CHAR(13) 
print 'INSERIMENTO NUOVA CATEGORIA ''' + @NewOSCategoryCode + ''''
print '---------------------------------------------------------------------'

declare @ProductCategoryIdOsLinux int
select @ProductCategoryIdOsLinux = ProductCategoryId from COMM_productCategories where productCategoryCode = 'OS-Linux'

if not exists(select 1 from COMM_ProductCategories where ProductCategoryCode = @NewOSCategoryCode)
begin

	INSERT INTO [dbo].[COMM_ProductCategories]
           ([ProductCategoryCode],[Name],[ParentCategoryID],[SellerSubjectID])
		 VALUES
		   (@NewOSCategoryCode,'Sistema Operativo Linux Proxmox',@ProductCategoryIdOsLinux,@CompanyId)
	SELECT @InsertedRows=@@ROWCOUNT
end

if @InsertedRows > 0 
begin
	print 'inserita famiglia ' + @NewOSCategoryCode
end
else
begin
	print 'nessuna operazione eseguita'
end

--Rollback