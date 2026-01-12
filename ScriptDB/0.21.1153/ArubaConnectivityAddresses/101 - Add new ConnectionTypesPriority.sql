USE [ArubaConnectivityAddresses]
GO

IF NOT EXISTS (SELECT 1 FROM ConnectionTypesPriority WHERE Code = 'FW_FTTS')
BEGIN
	INSERT INTO ConnectionTypesPriority(Id, Code, [Name], [Priority], [Enabled])
	VALUES (4, 'FW_FTTS', 'Fastweb FTTS', 4, 1)
END

IF NOT EXISTS (SELECT 1 FROM ConnectionTypesPriority WHERE Code = 'FW_FTTC_VULA')
BEGIN
	INSERT INTO ConnectionTypesPriority(Id, Code, [Name], [Priority], [Enabled])
	VALUES (5, 'FW_FTTC_VULA', 'Fastweb FTTC VULA', 5, 1)
END