USE ArubaDelivery
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

declare @table_name VARCHAR(50) = 'SslCertificateInstallServicesHistory'

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@table_name) and name='IdDominio')
BEGIN
	ALTER TABLE SslCertificateInstallServicesHistory
	Add [IdDominio] int null
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@table_name) and name='IdDominioTerzoLivello')
BEGIN
	ALTER TABLE SslCertificateInstallServicesHistory
	Add [IdDominioTerzoLivello] int null
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@table_name) and name='IdArticolo')
BEGIN
	ALTER TABLE SslCertificateInstallServicesHistory
	Add [IdArticolo] int null
END


IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@table_name) and name='UserIpAddress')
BEGIN
	ALTER TABLE SslCertificateInstallServicesHistory
	Add [UserIpAddress] varchar(15) null
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@table_name) and name='Name')
BEGIN
	ALTER TABLE SslCertificateInstallServicesHistory
	Add [Name] varchar(100) null
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@table_name) and name='Surname')
BEGIN
	ALTER TABLE SslCertificateInstallServicesHistory
	Add [Surname] varchar(255) null
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@table_name) and name='CodiceFiscale')
BEGIN
	ALTER TABLE SslCertificateInstallServicesHistory
	Add [CodiceFiscale] varchar(20) null
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@table_name) and name='PartitaIva')
BEGIN
	ALTER TABLE SslCertificateInstallServicesHistory
	Add [PartitaIva] varchar(50) null
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@table_name) and name='Email')
BEGIN
	ALTER TABLE SslCertificateInstallServicesHistory
	Add [Email] varchar(100) null
END