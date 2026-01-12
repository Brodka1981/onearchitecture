use ArubaCommSys

declare @TechnorailId int
declare @ProductId int
declare @ProductCode varchar(50)

set @ProductCode = 'PRO3_9_22B' 
set @TechnorailId = 5696
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end

set @ProductCode = 'BASIC1_2'  
set @TechnorailId = 1672
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1)  
begin    
insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1, @ProductId, @TechnorailId)   
end

set @ProductCode = 'BASIC2_2'  
set @TechnorailId = 1673
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1)  
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)
end


set @ProductCode = 'STD2_3'  
set @TechnorailId = 1806
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1)  
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'STD3_3'  
set @TechnorailId = 1814
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)
end


set @ProductCode = 'PRO1_5' 
set @TechnorailId = 1913
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'PRO2_5'  
set @TechnorailId = 1921
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'PRO3_5'  
set @TechnorailId = 1929
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'PRO4_4'  
set @TechnorailId = 1739
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'PRO_STORAGE1_5'  
set @TechnorailId = 1937
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'PRO_STORAGE2_5' 
set @TechnorailId = 1945
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1)  
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'PRO_STORAGE3_5'  
set @TechnorailId = 1953
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'HOUSING'
set @TechnorailId = 1710
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode) 
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'STD2_5_15A' 
set @TechnorailId = 2965
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1)
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'STD3_5_15A' 
set @TechnorailId = 2971
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'PRO1_6_15A' 
set @TechnorailId = 2977
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'PRO2_6_15A' 
set @TechnorailId = 2983
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'PRO3_7_15A' 
set @TechnorailId = 2989
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'PRO4_7_15A'
set @TechnorailId = 2995
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'PRO5_6_15A' 
set @TechnorailId = 3001
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'PRO_STORAGE1_6_15A' 
set @TechnorailId = 3007
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'PRO_STORAGE3_6_15A' 
set @TechnorailId = 3013
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'BASIC1_3_15B' 
set @TechnorailId = 3091
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'BASIC2_3_15B' 
set @TechnorailId = 3093
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)
end


set @ProductCode = 'PRO1_7_15C' 
set @TechnorailId = 3283
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'PRO_STORAGE2_7_15C' 
set @TechnorailId = 3289
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'PRO_STORAGE3_7_15C' 
set @TechnorailId = 3295
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'BASIC1_4_16A' 
set @TechnorailId = 3558
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode) 
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)   
end


set @ProductCode = 'BASIC2_4_16A' 
set @TechnorailId = 3560
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'STD1_5_16B'  
set @TechnorailId = 3688
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'STD2_6_17A' 
set @TechnorailId = 4263
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'STD3_6_17A' 
set @TechnorailId = 4269
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'BASIC1_5_19A' 
set @TechnorailId = 4669
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode) 
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'BASIC2_5_19A' 
set @TechnorailId = 4677
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'STD1_7_19A' 
set @TechnorailId = 4679
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'STD2_7_19A' 
set @TechnorailId = 4685
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'STD3_7_19A'
set @TechnorailId = 4691
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1)
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'PRO1_8_19A' 
set @TechnorailId = 4671
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'PRO3_8_19A' 
set @TechnorailId = 4697
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'PRO4_8_19A' 
set @TechnorailId = 4703
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'PRO5_8_19A' 
set @TechnorailId = 4709
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'PRO_STORAGE2_8_19A'  
set @TechnorailId = 4715
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1)
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId) 
end


set @ProductCode = 'PRO_STORAGE3_8_19A'
set @TechnorailId = 4721
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'STD2_8_20A' 
set @TechnorailId = 5219
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'STD3_8_20A' 
set @TechnorailId = 5225
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode) 
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'STD2_9_22B'
set @TechnorailId = 5687
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1)
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'STD3_9_22B' 
set @TechnorailId = 5690
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1)
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'STD4_9_22B' 
set @TechnorailId = 5693
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'PRO5_9_22B' 
set @TechnorailId = 5699
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1)
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'STO1_9_22B' 
set @TechnorailId = 5702
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'STO2_9_22B' 
set @TechnorailId = 5705
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode) 
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'STO3_9_22B' 
set @TechnorailId = 5708
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end


set @ProductCode = 'HOUSING22C' 
set @TechnorailId = 5894
set @ProductId = (select top 1 ProductId from COMM_Products where productCode=@ProductCode)
if not exists(select 1 from [COMM_ProductTechnorailSingleMappings] where ProductID = @ProductId and TechnorailId = @TechnorailId and MappingTypeId=1) 
begin    insert into [COMM_ProductTechnorailSingleMappings] (MappingTypeId,ProductId,TechnorailId)  values (1,@ProductId,@TechnorailId)  
end