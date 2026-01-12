USE [ArubaDelivery]
GO
/****** Object:  Script Date: 03/11/2016 12:28:11 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'HistorizeSslCertificateService')
	DROP PROCEDURE HistorizeSslCertificateService
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'HistorizeSslCertificateInstallService')
	DROP PROCEDURE HistorizeSslCertificateInstallService
GO