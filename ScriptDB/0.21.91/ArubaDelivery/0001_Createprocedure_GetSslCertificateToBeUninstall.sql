USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetSslCertificateToBeUninstall]    Script Date: 16/11/2016 15:17:35 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetSslCertificateToBeUninstall]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[GetSslCertificateToBeUninstall] AS' 
END
GO



ALTER PROCEDURE [dbo].[GetSslCertificateToBeUninstall]
	@NumberOfElements int
AS

Declare @SelectedRows TABLE(ID int, ServiceID int,ServiceIdToUninstall int, SslCertificateInstallServiceHostingTypeID int)

INSERT INTO @SelectedRows(ID, ServiceID,ServiceIdToUninstall,SslCertificateInstallServiceHostingTypeID)
SELECT TOP (@NumberOfElements) 
	a.ID,
	b.ServiceId,
	a.[ServiceID],
	c.[SslCertificateInstallServiceHostingTypeID]
FROM [dbo].[SslCertificateToRevoke] a 
inner join  SslCertificateServices b on a.ServiceId = b.ServiceId
inner join [dbo].[SslCertificateInstallServices] c on  c.ServiceId = a.ServiceId_Uninstalling
WHERE a.[SslCertificateServiceStatusID] = 0
order by a.[RequestInsertOnUtc]

SELECT  
	a.*,
	b.[SslCertificateInstallServiceHostingTypeID],
	b.ServiceID as CertificateServiceId
FROM [dbo].[SslCertificateToRevoke] a inner join @SelectedRows b on a.Id = b.Id




GO


