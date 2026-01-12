 SET XACT_ABORT ON
	BEGIN TRANSACTION		

		GO

		SET ANSI_NULLS ON
		SET QUOTED_IDENTIFIER ON
		SET ANSI_PADDING ON
		GO

		if not exists (select * from COMM_Currencies where CurrencyID = 1)
		begin
		
		--insert COMM_Currencies -> PLN
		INSERT INTO [dbo].COMM_Currencies (CurrencyID, CurrencyCode, EnglishName) 
		VALUES (1, 'PLN', 'Polish Zloty')
		
		end
		
		if not exists (select * from COMM_Currencies where CurrencyID = 2)
		begin
		
		--insert COMM_Currencies -> EUR
		INSERT INTO [dbo].COMM_Currencies (CurrencyID, CurrencyCode, EnglishName) 
		VALUES (2, 'EUR', 'Euro')
		
		end
		
		if not exists (select * from COMM_Currencies where CurrencyID = 3)
		begin
		
		--insert COMM_Currencies -> USD
		INSERT INTO [dbo].COMM_Currencies (CurrencyID, CurrencyCode, EnglishName) 
		VALUES (3, 'USD', 'US Dollar')
		
		end
				
		if not exists (select * from COMM_Currencies where CurrencyID = 4)
		begin
		
		--insert COMM_Currencies -> CHF
		INSERT INTO [dbo].COMM_Currencies (CurrencyID, CurrencyCode, EnglishName) 
		VALUES (4, 'CHF', 'Swiss franc')
		
		end
	
	COMMIT TRANSACTION