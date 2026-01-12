USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSpidL3Service')
    DROP PROCEDURE [dbo].[GetSpidL3Service]
GO

CREATE PROCEDURE [dbo].[GetSpidL3Service]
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
           , spidl3type.Code AS [SpidL3Code]
           , spidl3srv.[Duration] AS [SpidL3Duration]
           , spidl3srv.[Quantity] AS [SpidL3Quantity]
           , spidl3srv.[L3ServiceTypeId] AS [SpidL3ServiceTypeId]
           , spidl3srv.[CredentialId] as [CredentialID]
           , spidl3type.[Description] AS [SpidL3Description]
     FROM    [SpidL3Services] AS spidl3srv
     JOIN    [SpidL3Types] AS spidl3type ON spidl3type.Id = spidl3srv.L3ServiceTypeId
     JOIN    [Services] AS srv ON srv.ServiceID = spidl3srv.ServiceId
    WHERE    (@ServiceId IS NULL OR spidl3srv.[ServiceId] = @ServiceId)
      AND    (@CustomerId IS NULL OR srv.[CustomerId] = @CustomerId)
      AND    (@IncludeDeleted = 1 OR srv.ServiceStatusID <> 10)
 
    SET @returnValue = 1
 
END
GO
