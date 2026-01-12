

use [ArubaCommSys]

go
begin transaction
begin try


		declare @debug int = 0
		declare @ProductCategoryID int = null

		create table #temp
		(
			[ProductCode] [varchar](50) NOT NULL,
			[Name] [nvarchar](128) NOT NULL,
			[VatRateID] [int] NOT NULL,
			[SellerSubjectID] [int] NOT NULL,
			[ProductCategoryID] [int] NOT NULL,
			[DisplayName] [nvarchar](128) NULL
		)

		select @ProductCategoryID = [ProductCategoryID] from [dbo].[COMM_ProductCategories] where ProductCategoryCode = 'CLDCREDCONS_C';

		if (@ProductCategoryID is null) 
		begin
    		raiserror (50001,-1,-1, 'ProductCategoryID value non trovato ProductCategoryCode = CLDCREDCONS_C')
    		return
		end

		insert into #temp
		select 'CLDCREDCONS', 'Servizi Cloud a Consuntivo', 1,1,
		@ProductCategoryID,
		'Servizi Cloud a Consuntivo'
		 


		merge into [dbo].[COMM_Products] as p
		using #temp as t on t.ProductCode = p.ProductCode
			and t.ProductCategoryID = p.ProductCategoryID 
		when not matched then
		insert values
				(
				  t.ProductCode
				, t.Name
				, t.VatRateID
				, t.SellerSubjectID
				, t.ProductCategoryID
				, t.DisplayName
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