USE [ArubaDelivery]
GO
ALTER   PROCEDURE [dbo].[GetOffice365ForQuadratura]
AS
BEGIN
	
	SELECT 	
		S.LoginID,
		S.Login AS UsernameAruba,
        	o.PartnerCenterCustomerId AS TenantId,
        	o.SubscriptionId AS IdSottoscrizione,
		CoSer.Description AS PacchettoAcquistato,
		s.ActivatedOnUtc AS DataAttivazione,
		s.ExpiresOnUtc AS DataScadenza,
        	o.UserNameMicrosoft AS DominioPrimario,
		o.CustomerAdminPartnerCenterCustomerUserId AS IdUtenteAmministratore,
		s.Quantity AS NumeroLicenzeAcquistate,	
		st.Name as StatoSottoscrizione,
		o.Duration AS DurataRinnovoAutomatico,
		o.PrimaryDomainName DominioCliente,
        CASE 
            WHEN EXISTS (
                SELECT 1 
                FROM [SQLDBARUBA1].Technorail.dbo.ServiziAddebitiAutomatici ServiziAddebitiAutomatici 
                WHERE ServiziAddebitiAutomatici.ServiceID = S.ServiceID
                AND ServiziAddebitiAutomatici.ServiceType = 32
                AND ServiziAddebitiAutomatici.Enabled = 1
            ) 
            THEN 1
            ELSE 0
        END AS RinnovoAutomatico,
		s.ServiceStatusID
	FROM Office365Services o
	INNER JOIN Services S on o.ServiceID = S.ServiceID
	INNER JOIN ClassesOfService CoSer ON S.ClassOfServiceID = CoSer.ClassOfServiceID
	INNER JOIN ServiceStatuses st ON st.ServiceStatusID = s.ServiceStatusID
	ORDER BY S.CreatedOnUtc DESC
		
END
