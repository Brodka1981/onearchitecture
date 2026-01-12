SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSubConservationService')
	DROP PROCEDURE [dbo].[GetSubConservationService]
GO

CREATE PROCEDURE [dbo].[GetSubConservationService]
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
		   , srv.[LoginID]
		   , srv.[Login]
		   , srv.[ProvisioningTypeID]
		   , srv.[ActivatedOnUtc]
		   , srv.[ExpiresOnUtc]
		   , srv.[DeactivatedOnUtc]
		   , srv.[ClassOfServiceID]
		   , srv.[Quantity]
		   , srv.[ServiceStatusID]
		   , srv.[OrderID]
		   , srv.[SuspendedOnUtc]
	       , scsrv.[NClasses]
           , scsrv.[NGBStorage]
           , scsrv.[NUsers]
           , scsrv.[NArchives]
           , scsrv.[PECAddress]
           , scsrv.[UserName]
           , scsrv.[Duration]
     FROM    [SubConservationServices] AS scsrv
     JOIN    [Services] AS srv ON srv.ServiceID = scsrv.ServiceId
    WHERE    (@ServiceId IS NULL OR scsrv.[ServiceId] = @ServiceId)
	  AND    (@CustomerId IS NULL OR srv.[CustomerId] = @CustomerId)
	  AND    (@IncludeDeleted = 1 OR srv.ServiceStatusID <> 10)

	SET @returnValue = 1

END
GO

COMMIT TRAN
