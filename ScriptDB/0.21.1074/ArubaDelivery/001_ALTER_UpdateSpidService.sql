USE [ArubaDelivery]
GO

SET XACT_ABORT ON
GO

IF EXISTS ( SELECT 1 FROM sys.objects WHERE type = 'P' AND name = 'UpdateSpidService')
OR EXISTS ( SELECT 1 FROM sys.procedures WHERE name = 'UpdateSpidService')
BEGIN			
	DROP PROCEDURE [dbo].[UpdateSpidService]
END
GO

CREATE PROCEDURE [dbo].[UpdateSpidService]
	@ServiceId INT,
    @CredentialId NVARCHAR(100),
    @LevelType INT,
	@ActivationDateUtc DATETIME = NULL,
	@ExpirationDateUtc DATETIME,
	@StatusId INT
AS
BEGIN

    DECLARE  @_ServiceId INT
			,@_ActivationDateUtc DATETIME = NULL
			,@_ExpiresOnUtc DATETIME
			,@_ServiceStatusID INT;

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

    SELECT @_ServiceId = [ServiceId],
           @_ActivationDateUtc = [ActivatedOnUtc], 
		   @_ExpiresOnUtc = [ExpiresOnUtc], 
           @_ServiceStatusID = [ServiceStatusID] 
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

    IF
     (@_ExpiresOnUtc IS NULL OR (@ExpirationDateUtc IS NOT NULL AND @ExpirationDateUtc <> @_ExpiresOnUtc))
     OR 
     (@_ServiceStatusID IS NULL OR (@StatusId IS NOT NULL AND @StatusId <> @_ServiceStatusID))
    BEGIN

        -- Save actual in history
        EXEC USP_InsertServicesHistory @ServiceID, 'UpdateSpidService'

        -- save new information
        UPDATE [dbo].[Services]
           SET [ExpiresOnUtc] = COALESCE(@ExpirationDateUtc, [ExpiresOnUtc]),
               [ActivatedOnUtc] = COALESCE(@ActivationDateUtc, [ActivatedOnUtc]),
			   [ServiceStatusID] = COALESCE(@StatusId, [ServiceStatusID]),
               [ModifiedOnUtc] = GETUTCDATE()
         WHERE [ServiceId] = @ServiceID

    END
END
