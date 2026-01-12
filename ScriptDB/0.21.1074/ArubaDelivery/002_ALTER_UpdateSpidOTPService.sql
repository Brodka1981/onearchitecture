USE [ArubaDelivery]
GO

SET XACT_ABORT ON
GO

IF EXISTS ( SELECT 1 FROM sys.objects WHERE type = 'P' AND name = 'UpdateSpidOTPService')
OR EXISTS ( SELECT 1 FROM sys.procedures WHERE name = 'UpdateSpidOTPService')
BEGIN			
	DROP PROCEDURE [dbo].[UpdateSpidOTPService]
END
GO

CREATE PROCEDURE [dbo].[UpdateSpidOTPService]
	@ServiceId INT = NULL,
    @CredentialId INT = NULL,
	@OTPType INT = NULL,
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
        IF @CredentialId IS NULL OR @OTPType IS NULL
        BEGIN
            RAISERROR ('Service id or credential id must be valued.', 1, 1)
        END
        ELSE
        BEGIN
            SELECT TOP 1 @ServiceId = [ServiceId] 
			FROM [dbo].[SpidOTPServices] 
			WHERE [CredentialId] = @CredentialId 
			AND [OTPServiceTypeId] = @OTPType
        END
    END
	
	SELECT @_ServiceId = [ServiceId], @_Duration = [Duration], @_Quantity = [Quantity] 
    FROM [dbo].[SpidOTPServices] 
    WHERE [ServiceId] = @ServiceId

	IF @_ServiceId IS NULL
	BEGIN
		RAISERROR ('Service does not exist.', 1, 1)
	END
	
	IF (@DurationToUpdate IS NOT NULL AND @DurationToUpdate <> @_Duration) OR (@QuantityToUpdate IS NOT NULL AND @QuantityToUpdate <> @_Quantity)
    BEGIN
		
		-- Save actual in history
		EXEC USP_InsertServicesHistory @ServiceId, 'UpdateSpidOTPService'
		
		UPDATE [dbo].[SpidOTPServices] 
		SET 
			[Duration] = COALESCE(@DurationToUpdate, [Duration]),
			[Quantity] = COALESCE(@QuantityToUpdate, [Quantity])
		WHERE [ServiceId] = @_ServiceId
	END
END
