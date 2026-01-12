SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM SYS.OBJECTS WHERE TYPE = 'P' AND NAME = 'UpdateSpidL3Service')
	DROP PROCEDURE [dbo].[UpdateSpidL3Service]
GO

CREATE PROCEDURE [dbo].[UpdateSpidL3Service]
	@ServiceId INT = NULL,
    @CredentialId INT = NULL,
	@L3Type INT = NULL,
    @QuantityToUpdate INT = NULL,
    @DurationToUpdate INT = NULL
AS
BEGIN
	SET NOCOUNT ON
    
	DECLARE @_ServiceId INT
	DECLARE @_Duration INT
	DECLARE @_Quantity INT
   
    IF @ServiceId IS NULL
    BEGIN
        IF @CredentialId IS NULL OR @L3Type IS NULL
        BEGIN
            RAISERROR ('Service id or credential id must be valued.', 1, 1)
        END
        ELSE
        BEGIN
            SELECT TOP 1 @ServiceId = [ServiceId] 
			FROM [dbo].[SpidL3Services] 
			WHERE [CredentialId] = @CredentialId 
			AND [L3ServiceTypeId] = @L3Type
        END
    END

	SELECT @_ServiceId = [ServiceId], @_Duration = [Duration], @_Quantity = [Quantity] 
    FROM [dbo].[SpidL3Services] 
    WHERE [ServiceId] = @ServiceId

	IF @_ServiceId IS NULL
	BEGIN
		RAISERROR ('Service does not exist.', 1, 1)
	END
	
	IF (@DurationToUpdate IS NOT NULL AND @DurationToUpdate <> @_Duration) OR (@QuantityToUpdate IS NOT NULL AND @QuantityToUpdate <> @_Quantity)
    BEGIN
		UPDATE [dbo].[SpidL3Services] 
		SET 
			[Duration] = COALESCE(@DurationToUpdate, [Duration]),
			[Quantity] = COALESCE(@QuantityToUpdate, [Quantity])
		WHERE [ServiceId] = @_ServiceId
	END
END
GO

COMMIT TRAN
GO