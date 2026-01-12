Use ArubaCommSys
GO

DECLARE @idart int
DECLARE @ProdID int
DECLARE @PriceElemID int
DECLARE @descr nvarchar(120)
DECLARE @oldp float
DECLARE @newp float

DECLARE @REPRICING_NOV24 TABLE (
IDarticolo int,
descr nvarchar(120),
oldPrice float,
newPrice float
)

Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1296, 'Basic 1.1 Server', 19.9, 20.9)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1672, 'Basic 1.2 - Hardware', 19.9, 20.9)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3091, 'Basic 1.3 - Hardware', 19.9, 20.9)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3558, 'Basic 1.4 - Hardware', 25.9, 27.2)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4669, 'Basic 1.5 - Hardware', 25.9, 27.2)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1297, 'Basic 2.1 Server', 29.9, 31.4)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1673, 'Basic 2.2 - Hardware', 29.9, 31.4)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3093, 'Basic 2.3 - Hardware', 25.9, 27.2)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3560, 'Basic 2.4 - Hardware', 30.9, 32.45)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4677, 'Basic 2.5 - Hardware', 30.9, 32.45)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5508, 'Black Friday 21- Hardware', 113, 116.39)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1214, 'IBM x3550 - 2 disks', 186, 191.58)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1220, 'IBM x3650 - 6 disks', 230, 236.9)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1506, 'PRO 1.3 - Hardware', 186, 191.58)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1715, 'PRO 1.4 - Hardware', 153, 157.59)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1913, 'PRO 1.5 - Hardware', 114, 117.42)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1369, 'PRO 2.2 - Hardware', 197, 202.91)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1723, 'PRO 2.4 - Hardware', 175, 180.25)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1921, 'PRO 2.5 - Hardware', 117, 120.51)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1370, 'PRO 3.2 - Hardware', 230, 236.9)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1731, 'PRO 3.4 - Hardware', 208, 214.24)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1732, 'PRO 3.4 - Hardware MANAGED', 208, 214.24)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1929, 'PRO 3.5 - Hardware', 136, 140.08)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1747, 'PRO STORAGE 1.4 - Hardware', 263, 270.89)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1937, 'PRO STORAGE 1.5 - Hardware', 162, 166.86)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5702, 'PRO STORAGE 1.9 – Hardware', 46, 48.3)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3289, 'PRO STORAGE 2.7 - Hardware', 136, 140.08)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4715, 'PRO STORAGE 2.8 - Hardware', 130, 133.9)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5705, 'PRO STORAGE 2.9 – Hardware', 163, 167.89)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1953, 'PRO STORAGE 3.5 - Hardware', 162, 166.86)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3013, 'PRO STORAGE 3.6 - Hardware', 120, 123.6)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3295, 'PRO STORAGE 3.7 - Hardware', 142, 146.26)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4721, 'PRO STORAGE 3.8 - Hardware', 132, 135.96)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5708, 'PRO STORAGE 3.9 – Hardware', 181, 186.43)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2977, 'PROFESSIONAL 1.6 - Hardware', 102, 105.06)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3283, 'PROFESSIONAL 1.7 - Hardware', 105, 108.15)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3284, 'PROFESSIONAL 1.7 - Hardware MANAGED', 105, 108.15)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4671, 'PROFESSIONAL 1.8 - Hardware', 97, 99.91)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2984, 'PROFESSIONAL 2.6 - Hardware MANAGED', 103, 106.09)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2989, 'PROFESSIONAL 3.7 - Hardware', 130, 133.9)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2990, 'PROFESSIONAL 3.7 - Hardware MANAGED', 130, 133.9)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4697, 'PROFESSIONAL 3.8 - Hardware', 115, 118.45)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5696, 'PROFESSIONAL 3.9 – Hardware', 159, 163.77)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2995, 'PROFESSIONAL 4.7 - Hardware', 197, 202.91)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2996, 'PROFESSIONAL 4.7 - Hardware MANAGED', 197, 202.91)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4703, 'PROFESSIONAL 4.8 - Hardware', 185, 190.55)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4709, 'PROFESSIONAL 5.8 - Hardware', 292, 300.76)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5699, 'PROFESSIONAL 5.9 – Hardware', 257, 264.71)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2162, 'SP0001- Hardware', 47, 49.35)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2170, 'SP0002- Hardware', 59, 61.95)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2210, 'SP0006: Dell PowerEdge R210- Hardware', 42, 44.1)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2211, 'SP0006: Dell PowerEdge R210- Hardware MANAGED', 42, 44.1)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2218, 'SP0007: Dell PowerEdge R210- Hardware', 54, 56.7)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2226, 'SP0008: Dell PowerEdge R410- Hardware', 80, 82.4)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2242, 'SP0010: IBM System X3200 M2- Hardware', 35, 36.75)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2308, 'SP0013: IBM System X3550- Hardware', 64, 67.2)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2328, 'SP0014: Dell PowerEdge 1950- Hardware', 68, 71.4)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2394, 'SP0015: Dell PowerEdge R210- Hardware', 47, 49.35)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2418, 'SP0018: Dell PowerEdge R610- Hardware', 114, 117.42)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2601, 'SP0020: Dell PowerEdge R210- Hardware', 54, 56.7)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2675, 'SP0021: Dell PowerEdge R410- Hardware', 75, 78.75)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3345, 'SP0029: Dell PowerEdge R410- Hardware', 68, 71.4)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3613, 'SP0037: Dell PowerEdge R410- Hardware', 68, 71.4)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2699, 'SP0051 - Dell PowerEdge R210- Hardware', 47, 49.35)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3573, 'SP0052 - Dell PowerEdge R210 - * Becomes your property with an initial contract of at least 6 months - Hardware', 47, 49.35)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3581, 'SP0053 - Dell PowerEdge R210- Hardware', 46.9, 49.25)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3589, 'SP0054 - Dell PowerEdge R210- Hardware', 46.9, 49.25)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5002, 'SP0101 - Dell PowerEdge R210- Hardware', 36.9, 38.75)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4994, 'SP0102 - Dell PowerEdge R210- Hardware', 39.9, 41.9)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4986, 'SP0103 - Dell PowerEdge R210- Hardware', 44, 46.2)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4978, 'SP0104 - Dell PowerEdge R210- Hardware', 45.9, 48.2)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1603, 'Standard 1.2 - Hardware', 59, 61.95)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1798, 'STANDARD 1.3 - Hardware', 50, 52.5)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (3688, 'STANDARD 1.5 - Hardware', 44, 46.2)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4679, 'STANDARD 1.7 - Hardware', 38, 39.9)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4680, 'STANDARD 1.7 - Hardware MANAGED', 38, 39.9)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1611, 'Standard 2.2 - Hardware', 68, 71.4)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1806, 'STANDARD 2.3 - Hardware', 57, 59.85)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2965, 'STANDARD 2.5 - Hardware', 56, 58.8)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2966, 'STANDARD 2.5 - Hardware MANAGED', 56, 58.8)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4263, 'STANDARD 2.6 - Hardware', 53, 55.65)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4685, 'STANDARD 2.7 - Hardware', 59.9, 62.9)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4686, 'STANDARD 2.7 - Hardware MANAGED', 59.9, 62.9)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5219, 'STANDARD 2.8 – Hardware', 66, 69.3)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5687, 'STANDARD 2.9 – Hardware', 69, 72.45)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1814, 'STANDARD 3.3 - Hardware', 59, 61.95)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2971, 'STANDARD 3.5 - Hardware', 59, 61.95)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2972, 'STANDARD 3.5 - Hardware MANAGED', 59, 61.95)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4269, 'STANDARD 3.6 - Hardware', 57, 59.85)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4270, 'STANDARD 3.6 - Hardware MANAGED', 57, 59.85)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4691, 'STANDARD 3.7 - Hardware', 63.9, 67.1)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5225, 'STANDARD 3.8 – Hardware', 72, 75.6)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5690, 'STANDARD 3.9 – Hardware', 69, 72.45)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5693, 'STANDARD 4.9 – Hardware', 103, 106.09)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1357, 'STD 4.2 offer', 91, 93.73)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1358, 'STD 5.2 offer', 114, 117.42)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1175, 'STD1 Offer', 59, 61.95)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1178, 'STD4 Offer', 91, 93.73)
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1179, 'STD5 Offer', 114, 117.42)

DECLARE c_repricing CURSOR FOR
SELECT distinct R.IDarticolo, R.descr, R.oldPrice, R.newPrice, SM.ProductID, PE.PriceListElementID
from @REPRICING_NOV24 R 
inner join COMM_ProductTechnorailSingleMappings SM on SM.TechnorailID = R.IDarticolo and SM.MappingTypeID = 1
inner join COMM_PriceListElements PE on PE.ProductID = SM.ProductID and (PE.ValidityEndUtc is null OR PE.ValidityEndUtc > GETUTCDATE()) and PE.PricingTypeID in (2, 3)

OPEN c_repricing

FETCH NEXT FROM c_repricing
INTO @idart, @descr, @oldp, @newp, @ProdId, @PriceElemID

WHILE @@FETCH_STATUS = 0
BEGIN
	UPDATE COMM_PriceListElements set Price = @newp, ModifiedBy = 'REPRNOV24:' + CAST(@oldp as nvarchar(255)) where PriceListElementID = @PriceElemID

	FETCH NEXT FROM c_repricing
	INTO @idart, @descr, @oldp, @newp, @ProdId, @PriceElemID
END

CLOSE c_repricing
DEALLOCATE c_repricing
GO