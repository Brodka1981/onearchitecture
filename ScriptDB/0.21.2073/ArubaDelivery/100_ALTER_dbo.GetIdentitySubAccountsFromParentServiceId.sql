USE [ArubaDelivery]
GO
	
IF EXISTS (SELECT TOP 1 1 FROM sys.procedures WHERE name = 'GetIdentitySubAccountsFromParentServiceId')
OR EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE name = 'GetIdentitySubAccountsFromParentServiceId' AND type = 'P')
BEGIN
	PRINT 'DROP PROCEDURE [dbo].[GetIdentitySubAccountsFromParentServiceId]'
	DROP PROCEDURE [dbo].[GetIdentitySubAccountsFromParentServiceId]
END

PRINT 'CREATE PROCEDURE [dbo].[GetIdentitySubAccountsFromParentServiceId]'
GO

CREATE PROCEDURE [dbo].[GetIdentitySubAccountsFromParentServiceId]
	@ServiceId INT = 0,
	@IncludeDeleted BIT = 0,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN

	SET @errorDesc = NULL;
	SET @returnValue = 0;

	DECLARE @DeletedStatuID INT = 0, @ClassesOfServiceID INT = 0;

	SELECT @DeletedStatuID = ServiceStatusID
	  FROM [ArubaDelivery].[dbo].[ServiceStatuses] 
	 WHERE Name = 'Deleted'

	SELECT @ClassesOfServiceID = ClassOfServiceID
	  FROM [ArubaDelivery].[dbo].[ClassesOfService]
	 WHERE Description = 'Spid'

	IF(
	   (@DeletedStatuID IS NULL OR @DeletedStatuID <= 0)
	OR (@ClassesOfServiceID IS NULL OR @ClassesOfServiceID <= 0)
	)
	BEGIN	
		SET @returnValue = -1;
		SET @errorDesc = 'PARAMETERS NOT FOUND';
	END
	ELSE
	BEGIN 
		DECLARE @ParentIdentityType TABLE (ID INT);

		INSERT INTO @ParentIdentityType 
		     SELECT Id 
		       FROM [ArubaDelivery].[dbo].[SpidIdentityTypes] 
		      WHERE Code IN ('SPID_IDENTITY_INDIVIDUAL'
			                ,'SPID_IDENTITY_LEGAL'
							,'SPID_IDENTITY_PROFESSIONAL'
							) 
	
		-- check if service is a parent identity
		IF NOT EXISTS ( SELECT TOP 1 1
						  FROM [ArubaDelivery].[dbo].[Services] AS s 
					INNER JOIN [ArubaDelivery].[dbo].[SpidIdentityServices] AS id ON s.ServiceID = id.ServiceID
					INNER JOIN [ArubaDelivery].[dbo].[SpidIdentityTypes] AS tp ON tp.Id = id.IdentityServiceTypeId
						 WHERE 1=1
						   AND s.ParentServiceID IS NULL 
						   AND s.ClassOfServiceID = @ClassesOfServiceID
						   AND id.IdentityServiceTypeId IN (  SELECT Id FROM @ParentIdentityType )
						   AND S.ServiceID = @ServiceId
		)
		BEGIN	
			SET @returnValue = -2;
			SET @errorDesc = 'SERVICE IS NOT PARENT IDENTITY';
		END
		ELSE
		BEGIN
				SELECT s.ServiceId,
					   s.ServiceStatusID,
					   tp.Code,
					   id.IdentityId
				  FROM [ArubaDelivery].[dbo].[Services] AS s 
			INNER JOIN [ArubaDelivery].[dbo].[SpidIdentityServices] AS id ON s.ServiceID = id.ServiceID
			INNER JOIN [ArubaDelivery].[dbo].[SpidIdentityTypes] AS tp ON tp.Id = id.IdentityServiceTypeId
				 WHERE 1=1
				   AND id.IdentityServiceTypeId NOT IN (  SELECT Id FROM @ParentIdentityType )
				   AND s.ServiceID IN ( 
										SELECT DISTINCT spidsubaccount.ServiceId
						                  FROM [ArubaDelivery].[dbo].[Services] AS srv 
									INNER JOIN [ArubaDelivery].[dbo].[SpidIdentityServices] AS spididsrv ON srv.ServiceID = spididsrv.ServiceId
									INNER JOIN [ArubaDelivery].[dbo].[SpidIdentitySubAccount] AS spidsubaccount ON spidsubaccount.ParentIdentityId = spididsrv.IdentityId
										 WHERE srv.serviceid = @ServiceId 
										   AND srv.ParentServiceID IS NULL 
										   AND srv.ClassOfServiceID = @ClassesOfServiceID
										   AND spididsrv.IdentityId IS NOT NULL
										   AND LEN(spididsrv.IdentityId) > 0
										   AND spidsubaccount.ParentIdentityId IS NOT NULL  
										   AND LEN(spidsubaccount.ParentIdentityId) > 0 
										   AND (@IncludeDeleted = 1 OR srv.ServiceStatusID <> @DeletedStatuID)
					)
				  AND (@IncludeDeleted = 1 OR s.ServiceStatusID <> @DeletedStatuID)
		END
	END
END
