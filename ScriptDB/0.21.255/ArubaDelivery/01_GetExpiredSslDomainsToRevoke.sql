USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetExpiredSslDomainsToRevoke]    Script Date: 18/12/2017 10:25:46 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetExpiredSslDomainsToRevoke]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[GetExpiredSslDomainsToRevoke] AS' 
END
GO


ALTER procedure [dbo].[GetExpiredSslDomainsToRevoke]
AS

SET TRANSACTION ISOLATION LEVEL READ uncommitted

--Tutti i certificati 
--	1) Scaduti 
--	2) Non revocati (stato = 6) 
--	3) Che non hanno un rinnovo attivo 
--	4) A prescindere dallo stato dell'installazione 

SELECT 
	scs.ServiceID as CertificateServiceID,
	scs.DomainName as CertificateDomainName
FROM 
	[dbo].[Services] s 
inner join 
	SslCertificateServices scs on s.ServiceID = scs.ServiceID
WHERE  
	CONVERT(date, ExpiresOnUtc) < CONVERT(date, getdate()) -- Scaduti (< di oggi perchè gira alle 00:00:00)
	and scs.SslCertificateServiceStatusID <> 6 -- Non revocati
	--	(Non rinnovati)
	--	a parità di CA_Certificate_ID non ce ne devono essere con ExpiresOnUtc >= oggi
	--	altrimenti significa che c'è un rinnovo 
	--	NB: Se siamo in Errore Rinnovo nella tabella SslCertificateServices CA_Certificate_ID è NULL
	--	il WF di rinnovo come quello di generazione salva tutti i dati del certificato come ultimo step
	and CA_Certificate_ID not in 
	(
		SELECT scs.CA_Certificate_ID
		FROM 
			[dbo].[Services] s 
		inner join 
			SslCertificateServices scs on s.ServiceID = scs.ServiceID
		WHERE  
			CONVERT(date, ExpiresOnUtc) >= CONVERT(date, getdate()) -- (>= di oggi perchè gira alle 00:00:00)
	)
	and scs.ServiceID not in
	(
		SELECT ServiceID FROM SslCertificateToRevoke 
		WHERE  SslCertificateServiceStatusID = 13 OR SslCertificateServiceStatusID = 6	
	)

GO


