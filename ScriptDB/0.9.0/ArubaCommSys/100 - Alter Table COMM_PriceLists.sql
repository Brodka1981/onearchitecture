use ArubaCommSys
if not exists(select 1 from sys.columns where object_id = object_id('COMM_PriceLists') and name='ValidityBeginUtc')
	ALTER TABLE COMM_PriceLists ADD ValidityBeginUtc datetime NOT NULL DEFAULT(CAST('1900-01-01' AS DATETIME))  
GO	
