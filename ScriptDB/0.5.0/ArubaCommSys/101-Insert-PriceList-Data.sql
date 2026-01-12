 SET XACT_ABORT ON
	BEGIN TRANSACTION		

		GO

		SET ANSI_NULLS ON
		SET QUOTED_IDENTIFIER ON
		SET ANSI_PADDING ON
		GO

		if not exists (select * from COMM_PricingTypes where PricingTypeID = 1)
		begin
		
		--insert COMM_PricingTypes -> Attivazione
		INSERT INTO [dbo].COMM_PricingTypes (PricingTypeID, Description) 
		VALUES (1, 'Attivazione')
		
		end
		
		if not exists (select * from COMM_PricingTypes where PricingTypeID = 2)
		begin
		
		--insert  COMM_PricingTypes -> Primo ordine
		INSERT INTO [dbo].COMM_PricingTypes (PricingTypeID, Description) 
		VALUES (2, 'Primo ordine')
		
		end
	
		if not exists (select * from COMM_PricingTypes where PricingTypeID = 3)
		begin
		
		--insert COMM_PricingTypes -> Rinnovo
		INSERT INTO [dbo].COMM_PricingTypes (PricingTypeID, Description) 
		VALUES (3, 'Rinnovo')
		
		end
		
		if not exists (select * from COMM_PricingTypes where PricingTypeID = 4)
		begin
		
		--insert COMM_PricingTypes -> Upgrade
		INSERT INTO [dbo].COMM_PricingTypes (PricingTypeID, Description) 
		VALUES (4, 'Upgrade')
		
		end
		
		if not exists (select * from COMM_PricingTypes where PricingTypeID = 5)
		begin
		
		--insert COMM_PricingTypes -> Downgrade
		INSERT INTO [dbo].COMM_PricingTypes (PricingTypeID, Description) 
		VALUES (5, 'Downgrade')
		
		end
		
		if not exists (select * from COMM_PeriodTypes where PeriodTypeID = 10)
		begin
		
		--insert COMM_PeriodTypes -> anno/i
		INSERT INTO [dbo].COMM_PeriodTypes (PeriodTypeID, Description) 
		VALUES (10, 'anno/i')
		
		end
		
		if not exists (select * from COMM_PeriodTypes where PeriodTypeID = 15)
		begin
		
		--insert COMM_PeriodTypes -> mese/i
		INSERT INTO [dbo].COMM_PeriodTypes (PeriodTypeID, Description) 
		VALUES (15, 'mese/i')
		
		end
		
		if not exists (select * from [COMM_PriceListElementStatus] where StatusID = 1)
		begin
		
		--insert [COMM_PriceListElementStatus] -> Active
		INSERT INTO [dbo].[COMM_PriceListElementStatus] (StatusID, Description) 
		VALUES (1, 'Active')
		
		end
	
	COMMIT TRANSACTION