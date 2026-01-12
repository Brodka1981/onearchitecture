Use ArubaCommSys
GO

update COMM_PriceListElements SET Price = XYZ.NewPrice FROM
(select PSM.TechnorailID, PR.ProductCode, 
CAST(
		(CASE WHEN CHARINDEX('_', PR.ProductCode, LEN(PR.ProductCode)-1) > 0
		THEN SUBSTRING(PR.ProductCode, CHARINDEX('_', PR.ProductCode, LEN(PR.ProductCode)-1)+1, 99)
		ELSE SUBSTRING(PR.ProductCode, CHARINDEX('_', PR.ProductCode, LEN(PR.ProductCode)-2)+1, 99)
		END) AS int) * 12 as NewPrice
, PLE.PriceListElementID PLEId 
from COMM_PriceListElements PLE
inner join COMM_ProductTechnorailSingleMappings PSM on PSM.ProductID = PLE.ProductID
inner join COMM_Products PR on PR.ProductID = PSM.ProductID
where PLE.ProductId in(
select P.ProductId
from COMM_Products P
inner join COMM_ProductTechnorailSingleMappings SM on SM.ProductID = P.ProductID
where P.ProductCode like 'IP%'
and SM.TechnorailID in (364,
1274,
2947,
4783,
5989
)
)
and PSM.MappingTypeID = 1
) XYZ
WHERE PriceListElementID = XYZ.PLEId

GO