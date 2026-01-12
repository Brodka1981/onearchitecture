USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberServiceSvlan')
    DROP PROCEDURE [dbo].[AddFiberServiceSvlan]
GO

CREATE PROCEDURE [dbo].[AddFiberServiceSvlan]
(	
	@Pop VARCHAR(100),
	@Kit VARCHAR(100),
	@Svlan INT,
	@Priority INT,
	@IsActive INT = 1
)
AS
BEGIN

	DECLARE @errorMessage NVARCHAR(MAX)

	IF ISNULL(@Pop, '') = ''
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_POPNOTSPECIFIED|No POP specified.'
		RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END

	IF ISNULL(@Kit, '') = ''
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_KITNOTSPECIFIED|No Kit specified.'
		RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END

	IF @Svlan IS NULL
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_SVLANNOTSPECIFIED|No SVLAN specified.'
		RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END

	IF @Priority IS NULL
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_PRIORITYNOTSPECIFIED|No priority specified.'
		RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END

	IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = @Pop AND Kit = @Kit )
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_KITNOTEXIST|Specified Kit does not exist.|' + @Pop + '|' + @Kit
		RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END

	IF EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = @Pop AND Kit = @Kit AND Svlan = @Svlan)
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_SVLANALREADYEXIST|Specified SVLAN already exists.|' + @Pop + '|' + @Kit + '|' + CAST(@Svlan AS NVARCHAR(100))
		RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END

	SET XACT_ABORT ON

	BEGIN TRANSACTION
        
        INSERT INTO FiberServiceSvlans (
            Pop,
            Kit,
            Svlan,
            IsActive,
            [Priority],
            CreatedOnUtc
        )
        VALUES (
            @Pop,
            @Kit,
            @Svlan,
            @IsActive,
            @Priority,
            GETUTCDATE()
        )

        DECLARE @cvlanNumber INT = 2
        WHILE @cvlanNumber <= 4093 
        BEGIN

            INSERT INTO FiberServiceCvlans (
                Pop,
                Kit,
                Svlan,
                Cvlan,
                IsAvailable
            ) VALUES (
                @Pop,
                @Kit,
                @Svlan,
                @cvlanNumber,
                1
            )

            SET @cvlanNumber = @cvlanNumber + 1

        END

    COMMIT

END