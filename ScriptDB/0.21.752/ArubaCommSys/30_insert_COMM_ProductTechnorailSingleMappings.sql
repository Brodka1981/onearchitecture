

use [ArubaCommSys]

go
begin transaction
begin try


		declare @debug int = 0
		declare @ProductID int = null

		create table #temp
		(	[MappingTypeID] int,
			[ProductID] int,
			[TechnorailID] int,
			[IDVarianteArticolo_Technorail] int
		)

		select @ProductID = ProductId from [dbo].[COMM_Products] where ProductCode = 'CLDCREDCONS';

		if (@ProductID is null) 
		begin
    		raiserror (50001,-1,-1, 'ProductID value non trovato ProductCode = CLDCREDCONS')
    		return
		end

		insert into #temp
		select 1, @ProductID,5192,null
		 


		merge into [dbo].[COMM_ProductTechnorailSingleMappings] as p
		using #temp as t on t.ProductID = p.ProductID
			and t.TechnorailID = p.TechnorailID 
		when not matched then
		insert values
				(	  t.MappingTypeID
					, t.ProductID
					, t.TechnorailID
					, t.IDVarianteArticolo_Technorail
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