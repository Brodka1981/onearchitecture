USE [ArubaDelivery]
GO

CREATE OR ALTER PROCEDURE OneArch_GetLastOffice365AuthorizationLinksByServiceId
    @ServiceID INT
AS
BEGIN
    SELECT TOP 1 AuthorizationLinksGuid, CreationDate, ExpirationDate, ServiceID, IsValid, IsUsed, UsedDate
    FROM Office365AuthorizationLinks
    WHERE ServiceID = @ServiceID AND IsValid = 1 AND IsUsed = 0
    ORDER BY CreationDate DESC
END
GO