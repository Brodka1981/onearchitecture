USE [ArubaDelivery]
GO

CREATE OR ALTER PROCEDURE OneArch_SetOffice365AuthorizationLinksAsUsedByGuid
    @AuthorizationLinksGuid UNIQUEIDENTIFIER
AS
BEGIN
    -- Retrieve ServiceID from the specified row for later use
    DECLARE @ServiceID INT;
    SELECT @ServiceID = ServiceID
    FROM Office365AuthorizationLinks
    WHERE AuthorizationLinksGuid = @AuthorizationLinksGuid;

    -- Attempt to update the IsUsed status to 1 (used) and set UsedDate to the current date for the specified GUID
    UPDATE Office365AuthorizationLinks
    SET IsUsed = 1,
        UsedDate =  SYSDATETIME()
    WHERE AuthorizationLinksGuid = @AuthorizationLinksGuid;

    -- Set IsValid to false for all rows with the same ServiceID and where IsUsed is 0
    UPDATE Office365AuthorizationLinks
    SET IsValid = 0
    WHERE ServiceID = @ServiceID AND IsUsed = 0;
END
GO