--Begin Transaction 

print '------------------------------------------------------------------'
print '------------------------------------------------------------------'
print '-- RIPRISTINO NUOVO LISTINO DCSERVICE_22D DA EVENTUALE ROLLBACK --'
print '------------------------------------------------------------------'
print '------------------------------------------------------------------'

--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	
																																		
declare @NewPriceListId INT = NULL 
select @NewPriceListId = PriceListId From COMM_PriceLists Where PriceListCode = 'DCSERVICE_22D' And YEAR(ValidityBeginUtc) < 1900

if @NewPriceListId is not null
begin

	UPDATE [dbo].[COMM_PriceLists]
	SET ValidityBeginUtc = DATEADD(YEAR, 150, ValidityBeginUtc)
	WHERE PriceListId = @NewPriceListId

	declare @datalistino nvarchar(100) = (select FORMAT(ValidityBeginUtc, 'dd/MM/yyyy hh.mm.ss zzz tt') From COMM_PriceLists Where PriceListId = @NewPriceListId)
	print 'Listino ripristinato - data di inizio validità: ' + @datalistino 
	--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
end
ELSE
begin
	print 'Nessuna operazione eseguita'
end
	
			
--Rollback