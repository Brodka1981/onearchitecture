USE ArubaDelivery
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

declare @SslCertificateInstallServices VARCHAR(50) = 'SslCertificateInstallServices'

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@SslCertificateInstallServices) and name='IdDominio')
BEGIN
	ALTER TABLE SslCertificateInstallServices
	Add [IdDominio] int null
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@SslCertificateInstallServices) and name='IdDominioTerzoLivello')
BEGIN
	ALTER TABLE SslCertificateInstallServices
	Add [IdDominioTerzoLivello] int null
END


IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@SslCertificateInstallServices) and name='IdArticolo')
BEGIN
	ALTER TABLE SslCertificateInstallServices
	Add [IdArticolo] int null
END

