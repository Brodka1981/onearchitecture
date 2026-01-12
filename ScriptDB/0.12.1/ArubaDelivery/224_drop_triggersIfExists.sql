USE [ArubaDelivery]
GO
/****** Object:  Trigger [dbo].[tU_SslCertificateServices]    Script Date: 03/11/2016 12:28:11 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE [type] = 'TR' AND [name] = 'tU_SslCertificateServices')
    DROP TRIGGER tU_SslCertificateServices;
GO

IF EXISTS (SELECT * FROM sys.objects WHERE [type] = 'TR' AND [name] = 'tU_SslCertificateInstallServices')
    DROP TRIGGER tU_SslCertificateInstallServices;
GO