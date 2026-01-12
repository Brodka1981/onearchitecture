SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM SYS.OBJECTS WHERE TYPE = 'P' AND NAME = 'UpdateSpidService')
	DROP PROCEDURE [dbo].[UpdateSpidService]
GO

CREATE PROCEDURE [dbo].[UpdateSpidService]
	@ServiceId INT,
    @CredentialId NVARCHAR(100),
    @LevelType INT,
	@ExpirationDateUtc DATETIME,
	@StatusId INT
AS
BEGIN
    DECLARE @_ServiceId INT
    DECLARE @_ExpiresOnUtc DATETIME
    DECLARE @_ServiceStatusID INT

    IF @ServiceId IS NULL
    BEGIN
        IF @CredentialId IS NULL OR @LevelType NOT IN (1,2,3)
        BEGIN
            RAISERROR ('Service id or credential id must be valued.', 1, 1)
        END
        ELSE
        BEGIN
            SELECT @ServiceId = 
            CASE 
                WHEN @LevelType = 1 THEN (SELECT TOP 1 [ServiceId] FROM [dbo].[SpidIdentityServices] WHERE [IdentityId] = @CredentialId)
                WHEN @LevelType = 2 THEN (SELECT TOP 1 [ServiceId] FROM [dbo].[SpidOTPServices] WHERE [CredentialId] = CAST(@CredentialId AS INT))
                WHEN @LevelType = 3 THEN (SELECT TOP 1 [ServiceId] FROM [dbo].[SpidL3Services] WHERE [CredentialId] = CAST(@CredentialId AS INT))
            END
        END
    END

    SELECT @_ServiceId = [ServiceId], @_ExpiresOnUtc = [ExpiresOnUtc], @_ServiceStatusID = [ServiceStatusID] 
    FROM [dbo].[Services] 
    WHERE [ServiceId] = @ServiceID

	IF @_ServiceId IS NULL
	BEGIN
		RAISERROR ('Service does not exist.', 1, 1)
	END
	
	IF @StatusId IS NOT NULL AND NOT EXISTS(SELECT * FROM [ServiceStatuses] WHERE [ServiceStatusId] = @StatusId)
	BEGIN
		RAISERROR ('Service status does not exist.', 1, 1)
	END

    IF (@ExpirationDateUtc IS NOT NULL AND @ExpirationDateUtc <> @_ExpiresOnUtc) OR (@StatusId IS NOT NULL AND @StatusId <> @_ServiceStatusID)
    BEGIN
        UPDATE [dbo].[Services]
        SET 
            [ExpiresOnUtc] = COALESCE(@ExpirationDateUtc, [ExpiresOnUtc]),
            [ServiceStatusID] = COALESCE(@StatusId, [ServiceStatusID]),
            [ModifiedOnUtc] = GETUTCDATE()
        WHERE [ServiceId] = @ServiceID
    END
END
GO

COMMIT TRAN
GO
