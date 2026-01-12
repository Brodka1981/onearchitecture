SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'GetSpidIdentityService')
	DROP PROCEDURE [dbo].[GetSpidIdentityService]
GO

CREATE PROCEDURE [dbo].[GetSpidIdentityService]
	@ServiceId INT = NULL,
	@CustomerId INT = NULL,
	@IncludeDeleted BIT = 0,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN

	SET NOCOUNT ON

	IF @ServiceId IS NULL AND @CustomerId IS NULL BEGIN		
		SET @errorDesc = 'Either ServiceId or CustomerId can be null, but not both.'
		SET @returnValue = -1
		RETURN
	END

    SELECT   srv.[ServiceID]
		   , srv.[ParentServiceID]
		   , srv.[CompanyID]
		   , srv.[CustomerID]
		   , srv.[ProvisioningTypeID]
		   , srv.[ActivatedOnUtc]
		   , srv.[ExpiresOnUtc]
		   , srv.[DeactivatedOnUtc]
		   , srv.[ClassOfServiceID]
		   , srv.[Quantity]
		   , srv.[ServiceStatusID]
		   , srv.[OrderID]
		   , srv.[SuspendedOnUtc]
	       , spididsrv.[IdentificationTypeId] AS [SpidIdentificationTypeId]
		   , spididsrv.[IdentityId] AS [SpidIdentityId]
		   , spididsrv.[EncryptedIdentityId] AS [SpidEncryptedIdentityId] 
		   , spidid.[Code] AS [SpidIdentificationTypeCode]
		   , spidid.[Description] AS [SpidIdentificationTypeDescription]
		   , spididt.[Code] AS [SpidIdentityTypeCode]
		   , spididt.[Description] AS [SpidIdentityTypeDescription]
     FROM    [SpidIdentityServices] AS spididsrv
     JOIN    [SpidIdentificationTypes] AS spidid ON spidid.Id = spididsrv.IdentificationTypeId
	 JOIN    [SpidIdentityTypes] AS spididt ON spididt.Id = spididsrv.IdentityServiceTypeId
     JOIN    [Services] AS srv ON srv.ServiceID = spididsrv.ServiceId
    WHERE    (@ServiceId IS NULL OR spididsrv.[ServiceId] = @ServiceId)
	  AND    (@CustomerId IS NULL OR srv.[CustomerId] = @CustomerId)
	  AND    (@IncludeDeleted = 1 OR srv.ServiceStatusID <> 10)

	SET @returnValue = 1

END
GO

COMMIT TRAN
GO