USE ArubaDelivery; 
DECLARE @Login VARCHAR(50) = 'admin-intranet@aruba.it'
DECLARE @DomainName VARCHAR(50) =	
									'pippo20240927.com';
									--'pippoplutopaperino2024.it';
									--'supersitetomanage.com' --	www.supersitetomanage.com	
									--'pippoplutopaperino2024.it';	--Login: 10847894@aruba.it 'test-02-dominio.com'; --
									--'foxwindowsamsm111.com';-- '8684sslwin.eu'; --[TestMethod]public void Generate_Certificate_Install_Basekit()
									
									-- 'marcorossitorino2.com'-- ; 
DECLARE @CodiceFiscale		VARCHAR(50) = 'DDOJHN80A01F205Z';
DECLARE @CreatedOnUtc		DateTime	= '2004-09-25 05:00:00.000'; --'2024-09-25 05:00:00.000';
DECLARE @ServiceStatusID	INT			= 
											NULL;
											--2   -- Active 1   -- 1 = Activating   11 = ActivatingError
DECLARE @ServiceID			INT			=	
											NULL;
											--2224509;
set transaction isolation level read uncommitted; 
--	"MessageId": 63061710, "ServiceID": 2224388
SELECT 
	   scs.ServiceID, s.ParentServiceID
      ,scs.DomainName
      ,scs.Certificate_SerialNumber
      ,scs.SslCertificateServiceStatusID, scs.Name as SslCertificateServiceStatusName
	  ,ss.ServiceStatusID, ss.Name as ServiceStatusName
      ,scs.GeneratingOnUtc, scs.GeneratedOnUtc
	  ,DATEDIFF(SECOND, scs.GeneratingOnUtc, scs.GeneratedOnUtc) GenDurationSec
	  --,DATEDIFF(MINUTE, scs.GeneratingOnUtc, scs.GeneratedOnUtc) GenDurationMin
	  ,scs.GeneratingBy
	  ,s.ProvisioningTypeID ProvTypeId, pt.Description 
      ,scs.CSR_ID,		scs.CA_Certificate_ID
      ,scs.RevokingOnUtc, scs.RevokedOnUtc
	  ,DATEDIFF(SECOND, scs.RevokingOnUtc, scs.RevokedOnUtc) RevokeDurationSec
	  ,scs.RevokingBy
      ,scs.SuspendingOnUtc, scs.SuspendingBy, scs.SuspendedOnUtc
      ,scs.ReactivatingOnUtc, scs.ReactivatingBy, scs.ReactivatedOnUtc
      ,scs.NotRenew
      --,scs.Note
      ,scs.UserIpAddress
      --,scs.Name, scs.Surname, scs.CodiceFiscale, scs.PartitaIva
      ,scs.Email
	  ,scs.SslCertificateTypeID, sct.SslCertificateTypeShortname, sct.SslCertificateTypeDesc
      --,scs.Certificate_Policy, scs.SslCertificateTypeID
  FROM 
				SslCertificateServices  scs
		JOIN	Services				s				ON s.ServiceID = scs.ServiceID
		JOIN	ServiceStatuses			ss				ON ss.ServiceStatusID = s.ServiceStatusID
		JOIN	SslCertificateServiceStatuses	scss	ON scss.SslCertificateServiceStatusID = scs.SslCertificateServiceStatusID
		JOIN	SslCertificateTypes		sct				ON sct.SslCertificateTypeID = scs.SslCertificateTypeID
		JOIN	ProvisioningTypes		pt				ON pt.ProvisioningTypeID = s.ProvisioningTypeID

WHERE 
	scs.DomainName = @DomainName
	AND scs.GeneratingOnUtc >= @CreatedOnUtc
	AND (@ServiceStatusID IS NULL OR @ServiceStatusID IS NOT NULL AND @ServiceStatusID = s.ServiceStatusID)
	AND (@ServiceID IS NULL OR @ServiceID IS NOT NULL AND @ServiceID = s.ServiceID)
	
ORDER BY ServiceID DESC
