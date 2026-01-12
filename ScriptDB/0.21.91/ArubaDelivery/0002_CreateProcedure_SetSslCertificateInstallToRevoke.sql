USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[SetSslCertificateInstallToRevoke]    Script Date: 05/12/2016 12:09:33 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SetSslCertificateInstallToRevoke]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[SetSslCertificateInstallToRevoke] AS' 
END
GO


ALTER PROCEDURE [dbo].[SetSslCertificateInstallToRevoke]
AS

 UPDATE 
	[dbo].[SslCertificateToRevoke]
 SET SslCertificateServiceStatusId = 13 --To Be Revoke
 FROM 
	[dbo].[SslCertificateToRevoke] a
 inner join 
	[dbo].[SslCertificateServices] b on a.ServiceId = b.ServiceId
 inner join 
	[dbo].[SslCertificateInstallServices] c on c.ServiceId = a.ServiceId_Uninstalling
 WHERE 
	a.SslCertificateServiceStatusId = 5 -- Revoking
 AND 
	c.SslCertificateInstallServiceStatusID in (4,5,6) 

GO
