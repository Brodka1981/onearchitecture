USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ConnectionTypesPriority')
BEGIN

	CREATE TABLE ConnectionTypesPriority(
		Id INT NOT NULL,
		Code NVARCHAR(50) NOT NULL,
		[Name] NVARCHAR(50) NOT NULL,
		[Priority] INT NOT NULL,
		[Enabled] BIT NOT NULL,
	CONSTRAINT [PK_ConnectionTypesPriority] PRIMARY KEY CLUSTERED (Id ASC))

END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'ConnectionTypesPriority') AND [name] = 'DF_ConnectionTypesPriority_Enabled')
BEGIN
	ALTER TABLE ConnectionTypesPriority ADD CONSTRAINT DF_ConnectionTypesPriority_Enabled DEFAULT ((0)) FOR [Enabled]
END


IF NOT EXISTS (SELECT 1 FROM ConnectionTypesPriority WHERE Code = 'OF_FTTH')
BEGIN
	INSERT INTO ConnectionTypesPriority(Id, Code, [Name], [Priority], [Enabled])
	VALUES (1, 'OF_FTTH', 'Open Fiber FTTH', 1, 1)
END

IF NOT EXISTS (SELECT 1 FROM ConnectionTypesPriority WHERE Code = 'FW_FTTH_GPON')
BEGIN
	INSERT INTO ConnectionTypesPriority(Id, Code, [Name], [Priority], [Enabled])
	VALUES (2, 'FW_FTTH_GPON', 'Fastweb FTTH GPON', 2, 0)
END

IF NOT EXISTS (SELECT 1 FROM ConnectionTypesPriority WHERE Code = 'FW_FTTH_VULA_TI')
BEGIN
	INSERT INTO ConnectionTypesPriority(Id, Code, [Name], [Priority], [Enabled])
	VALUES (3, 'FW_FTTH_VULA_TI', 'Fastweb FTTH VULA TI', 3, 0)
END