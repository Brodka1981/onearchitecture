USE [ArubaDelivery]
GO

-- Definition of a stored procedure to create a new authorization link
CREATE OR ALTER PROCEDURE OneArch_CreateAuthorizationLinkByServiceID
    @ServiceID INT
AS
BEGIN
    -- Variable to hold the new GUID
    DECLARE @AuthorizationLinksGuid UNIQUEIDENTIFIER

    -- Variable to check the existence of the GUID
    DECLARE @Exists INT

    -- Loop to generate a new GUID until a unique one is found
    SET @Exists = 1
    WHILE @Exists <> 0
    BEGIN
        -- Generate a new GUID
        SET @AuthorizationLinksGuid = NEWID()

        -- Check if the GUID already exists
        SELECT @Exists = COUNT(*)
        FROM Office365AuthorizationLinks
        WHERE AuthorizationLinksGuid = @AuthorizationLinksGuid

        -- If @Exists is 0, the GUID does not exist and can exit the loop
        IF @Exists = 0
            BREAK
    END

    -- Set the creation and expiration dates
    DECLARE @CreationDate DATE =  SYSDATETIME()
    DECLARE @ExpirationDate DATE = DATEADD(MONTH, 3, @CreationDate)

    -- Inserts the new record into the Office365AuthorizationLinks table
    INSERT INTO Office365AuthorizationLinks (AuthorizationLinksGuid, CreationDate, ExpirationDate, ServiceID, IsValid, IsUsed, UsedDate)
    VALUES (@AuthorizationLinksGuid, @CreationDate, @ExpirationDate, @ServiceID, 1, 0, NULL)

    -- Returns the newly created row
    SELECT *
    FROM Office365AuthorizationLinks
    WHERE AuthorizationLinksGuid = @AuthorizationLinksGuid
END
GO
