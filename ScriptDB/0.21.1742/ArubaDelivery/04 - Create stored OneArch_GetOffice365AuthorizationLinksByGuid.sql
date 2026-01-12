USE [ArubaDelivery]
GO

CREATE OR ALTER PROCEDURE OneArch_GetOffice365AuthorizationLinksByGuid
    @AuthorizationLinksGuid UNIQUEIDENTIFIER
AS
BEGIN
    -- Select and return the details of the updated row
    SELECT TOP 1 AuthorizationLinksGuid, CreationDate, ExpirationDate, ServiceID, IsValid, IsUsed, UsedDate
    FROM Office365AuthorizationLinks
    WHERE AuthorizationLinksGuid = @AuthorizationLinksGuid
    ORDER BY CreationDate DESC
END
GO