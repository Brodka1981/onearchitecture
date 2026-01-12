use ArubaCommSys

insert into COMM_ProductTechnorailSingleMappings(MappingTypeID,ProductID,TechnorailID,IDVarianteArticolo_Technorail)
select    1 MappingTypeID,map.ProductID,art.idarticolo TechnorailID,null IDVarianteArticolo_Technorail
from    SQLDBARUBA1.Technorail.dbo.ServerDedicati_ArticoliServer art
inner join COMM_ProductTechnorailSingleMappings map on map.TechnorailID = art.idarticolo and map.MappingTypeID = 3
where art.idtipoarticoloserver=1
and not exists (select 1 from COMM_ProductTechnorailSingleMappings checkMap where checkMap.ProductID = map.ProductID and checkMap.TechnorailID = art.idarticolo and checkMap.MappingTypeID = 1)