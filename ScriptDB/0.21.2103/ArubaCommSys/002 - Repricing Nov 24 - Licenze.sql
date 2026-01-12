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

Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2096, 'Windows Remote Desktop Services Licenses, 5 users', 38.75, 42.5 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2097, 'Windows Remote Desktop Services Licenses, 10 users', 77.5, 85 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2098, 'Windows Remote Desktop Services Licenses, 20 users', 155, 170 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2099, 'Windows Remote Desktop Services Licenses, 50 users', 387.5, 425 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (902, 'MS SQL 2005 Standard Edition', 344, 380 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1320, 'MS SQL Server 2008 Web Edition', 5.5, 6 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2028, 'SQL Server 2008 R2 Web', 5.5, 6 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2030, 'SQL Server 2008 R2 Standard', 86, 95 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2032, 'SQL Server 2012 Web', 5.5, 6 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2928, 'SQL Server 2014 Web', 5.5, 6 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4147, 'SQL Server 2016 Web', 22, 24 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4280, 'SQL Server 2016 Web', 5.5, 6 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4628, 'SQL Server 2017 Web Edition', 5.5, 6 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4799, 'SQL Server 2014 Web', 5.5, 6 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4802, 'SQL Server 2016 Web', 5.5, 6 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4803, 'SQL Server 2016 Standard', 86, 95 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4804, 'SQL Server 2016 Enterprise', 300, 350 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4805, 'SQL Server 2017 Web', 5.5, 6 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4806, 'SQL Server 2017 Standard', 86, 95 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4807, 'SQL Server 2017 Enterprise', 300, 350 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5865, 'SQL Server 2019 Web', 5.5, 6 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5866, 'SQL Server 2019 Standard', 86, 95 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5867, 'SQL Server 2019 Enterprise', 300, 350 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (6306, 'SQL Server 2016 Web', 5.5, 6 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (6307, 'SQL Server 2016 Standard', 84, 95 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (6347, 'SQL Server 2022 Web', 5.5, 6 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (6348, 'SQL Server 2022 Standard', 86, 95 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (6349, 'SQL Server 2022 Enterprise', 300, 350 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (400, 'Windows Server 2003 Standard Edition 32bit', 24, 28 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1318, 'Windows Server 2008 Standard 64bit', 3, 3.5 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (1795, 'Windows Server 2008 R2 Standard 64bit', 24, 28 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2024, 'Windows Server 2012 R2 Standard 64bit', 24, 28 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2025, 'Windows Server 2012 R2 Datacenter 64bit', 160, 176 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4278, 'Windows Server 2016 Standard 64bit', 3, 3.5 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4626, 'Windows Server 2019 Standard 64bit', 3, 3.5 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4792, 'Windows Server 2012 R2 Standard 64bit', 24, 28 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4794, 'Windows Server 2016 Standard 64bit', 3, 3.5 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4795, 'Windows Server 2016 Datacenter 64bit', 20, 22 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4796, 'Windows Server 2019 Standard 64bit', 3, 3.5 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (4797, 'Windows Server 2019 Datacenter 64bit', 20, 22 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5577, 'Windows Server 2022 Standard 64bit', 3, 3.5 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (5578, 'Windows Server 2022 Datacenter 64bit', 20, 22 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (6304, 'Windows Server 2016 64bit', 11.68, 13 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (6305, 'Windows Server 2019 64bit', 11.68, 13 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (7118, 'Windows Server 2022 Standard 64bit + Latest CUDA Driver', 3, 3.5 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (7119, 'Windows Server 2022 Datacenter  64bit + Latest CUDA Driver', 20, 22 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2123, 'Plesk Windows Server 10 Domains', 5.9, 6.9 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2126, 'Plesk Power Pack (Windows version)', 8, 10.9 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2344, 'Plesk Linux Server 10 Domains', 5, 6.9 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2345, 'Plesk Linux Server 100 Domains', 15, 30.9 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2346, 'Plesk Linux Server Unlimited Domains', 22, 30.9 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2862, 'Plesk 12 Web Admin Edition (10 domains)', 5.9, 6.9 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2863, 'Plesk 12 Web Host Edition (unlimited domains)', 21.9, 30.9 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2920, 'Plesk 12 Web Pro Edition (30 domains)', 7.9, 11.9 )
Insert into @REPRICING_NOV24 (IDarticolo, descr, oldPrice, newPrice) VALUES (2925, 'Plesk Language Pack', 3.2, 3.5 )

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