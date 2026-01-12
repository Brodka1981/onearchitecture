USE [ArubaDelivery]
GO

SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Notes' AND Object_ID = Object_ID(N'SslCertificateToRevoke'))
BEGIN
	ALTER TABLE [dbo].SslCertificateToRevoke ADD Notes nvarchar(max) NULL
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'UserIns' AND Object_ID = Object_ID(N'SslCertificateToRevoke'))
BEGIN
	ALTER TABLE [dbo].SslCertificateToRevoke ADD UserIns nvarchar(max) NULL
END

COMMIT