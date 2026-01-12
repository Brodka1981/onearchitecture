use ArubaCommSys

if not exists (select 1 from COMM_PricingTypes where PricingTypeID=6)
begin

	INSERT INTO [dbo].[COMM_PricingTypes]
           ([PricingTypeID]
           ,[Description])
     VALUES
           (6,'Attivazione Rinnovo')

end

if not exists (select 1 from COMM_PricingTypes where PricingTypeID=7)
begin

	INSERT INTO [dbo].[COMM_PricingTypes]
           ([PricingTypeID]
           ,[Description])
     VALUES
           (7,'Attivazione Upgrade')

end
