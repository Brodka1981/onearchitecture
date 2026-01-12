USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_GetSslCertificateToBeCheckedInstallation]    Script Date: 08/08/2022 16:21:26 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[USP_GetSslCertificateToBeCheckedInstallation]
	@PageSize int = 10000,
	@FromDays int = 180, -- 6 month ago
	@ToDays int = 7
AS
BEGIN
	SET ANSI_NULLS ON

	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED

	DECLARE @From DATE = CONVERT(DATE, DATEADD(day, -@FromDays, SYSDATETIME()));
	DECLARE @To DATE = CONVERT(DATE, DATEADD(day, -@ToDays, SYSDATETIME()));

	SELECT TOP (@PageSize) Id AS LogId
	    ,StartTime
		,log.ServiceId as OldServiceId
		,(SELECT MAX(S.ServiceId) 
		  FROM Services AS S WITH(NOLOCK) INNER JOIN SslCertificateServices AS SCS WITH(NOLOCK) ON SCS.ServiceID = S.ServiceID 
		  WHERE SCS.DomainName = log.DomainName 
			AND S.ServiceID > log.ServiceId
			AND SCS.SslCertificateServiceStatusID IN (SELECT SslCertificateServiceStatusId
													  FROM SslCertificateServiceStatuses  WITH(NOLOCK)
													  WHERE Name IN ('Generated', 'Renewed'))) AS NewServiceId
		,DomainName
		,OrderId
		,HasInstallation
		,DomainExpiredOrNotValidOrder
		,ObjectSerialized
		,HasError
		,Error 
		,Checked 
	FROM ArubaDelivery.dbo.SslCertificateRenewLog AS log WITH(NOLOCK)
	WHERE log.ServiceId = ( -- ServiceId del certificato da rinnovare, non di quello già rinnovato
			-- Recupero il rinnovo di certificato più recente per ogni dominio
			SELECT MAX(inner_log.ServiceId)
			FROM ArubaDelivery.dbo.SslCertificateRenewLog AS inner_log WITH(NOLOCK)
			WHERE inner_log.DomainName = log.DomainName
			)
		AND log.Id = (
			-- Recupero il log più recente associato al certificato di sopra
			SELECT MAX(inner_log.Id)
			FROM ArubaDelivery.dbo.SslCertificateRenewLog AS inner_log WITH(NOLOCK)
			WHERE inner_log.ServiceId = log.ServiceId
			)
		AND log.ObjectSerialized IS NOT NULL
		AND log.Checked = 0 -- Record non ancora controllati
		AND CONVERT(DATE, log.StartTime) >= @From
		AND CONVERT(DATE, log.StartTime) < @To
	ORDER BY log.Id ASC
END
GO
