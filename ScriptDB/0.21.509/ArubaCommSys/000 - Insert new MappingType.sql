use ArubaCommSys

if not exists (select 1 from COMM_ProductTechnorailSingleMappingTypes where MappingTypeID=6)
begin

	INSERT INTO [dbo].[COMM_ProductTechnorailSingleMappingTypes]
           ([MappingTypeID]
           ,[Description])
     VALUES
           (6,
            'Product Activation to Article')
end
