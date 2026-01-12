SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

USE [ArubaDelivery]
GO

IF NOT EXISTS (select * from sys.columns where Name = N'NotRenew' and Object_ID = Object_ID(N'SslCertificateServicesHistory'))
BEGIN
 	ALTER TABLE SslCertificateServicesHistory
	ADD NotRenew bit default 0 not  NULL	
END

IF NOT EXISTS (select * from sys.columns where Name = N'Certificate_SerialNumber' and Object_ID = Object_ID(N'SslCertificateServicesHistory'))
BEGIN
 	ALTER TABLE SslCertificateServicesHistory
	ADD Certificate_SerialNumber NVARCHAR(50) NULL
END
GO 

COMMIT
GO