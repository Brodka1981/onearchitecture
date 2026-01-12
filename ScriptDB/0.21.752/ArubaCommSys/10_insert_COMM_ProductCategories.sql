
use [ArubaCommSys]

go
begin transaction
begin try


		declare @debug int =0
		declare @ParentCategoryID int 


		create table #temp
		(
			[ProductCategoryCode] varchar(50),
			[Name] nvarchar(50),
			[ParentCategoryID] int,
			[SellerSubjectID] int
		)
		 
		select @ParentCategoryID = ProductCategoryID from [dbo].[COMM_ProductCategories] where ProductCategoryCode = 'CLOUD'

		insert into #temp
		select 'CLDCREDCONS_C', 'Servizi Cloud a Consuntivo', @ParentCategoryID ,1

		if(@debug=1)
			select * from  #temp

		merge into [dbo].[COMM_ProductCategories] as pc
		using #temp as t on t.ProductCategoryCode = pc.ProductCategoryCode
		when not matched then
		insert values
				(
				  t.ProductCategoryCode
				, t.Name
				, t.ParentCategoryID
				, t.SellerSubjectID
				);

   if(@debug=0)
	begin
		commit transaction
	end else begin
		rollback transaction
	end    
    

 end try
begin catch
    rollback transaction
    declare @ErrorMessage nvarchar(4000);
    declare @ErrorSeverity int;
    declare @ErrorState int;
    
    select
        @ErrorMessage = ERROR_MESSAGE(),
        @ErrorSeverity = ERROR_SEVERITY(),
        @ErrorState = ERROR_STATE();
        
    raiserror(@ErrorMessage,
              @ErrorSeverity,
              @ErrorState)
    return
end catch	