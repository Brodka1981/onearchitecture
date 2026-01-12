USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetAndLockFiberServiceCvlan')
    DROP PROCEDURE [dbo].[GetAndLockFiberServiceCvlan]
GO

CREATE PROCEDURE [dbo].[GetAndLockFiberServiceCvlan]
(	
	@Pop VARCHAR(100)
)
AS
BEGIN

    IF 1 != 1
    BEGIN
        SELECT 
            CAST(NULL AS VARCHAR(100)) Kit,
            CAST(NULL AS INT) Svlan,
            CAST(NULL AS INT) Cvlan,
			CAST(NULL AS INT) CvlanTotal,
            CAST(NULL AS INT) CvlanAvailable,
            CAST(NULL AS INT) CvlanPercantageUsage
    END

	DECLARE @errorMessage NVARCHAR(MAX)

	IF ISNULL(@Pop, '') = ''
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_POPNOTSPECIFIED|No POP specified.'
		RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END

	IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = @Pop)
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_POPNOTEXIST|Specified POP does not exist.|' + @Pop
		RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END
	
	DECLARE @Kit VARCHAR(100)
	DECLARE @Svlan INT
	DECLARE @Cvlan INT
	DECLARE @CvlanFound BIT = 0

	BEGIN TRANSACTION

		SELECT TOP 1 
			@CvlanFound = 1,
			@Kit = FSCvlans.Kit, 
			@Svlan = FSCvlans.Svlan, 
			@Cvlan = FSCvlans.Cvlan
		FROM FiberServiceCvlans FSCvlans WITH(UPDLOCK, READPAST)
		JOIN FiberServiceSvlans FSSvlans ON FSSvlans.Pop = FSCvlans.Pop AND FSSvlans.Kit = FSCvlans.Kit AND FSSvlans.Svlan = FSCvlans.Svlan
		JOIN FiberServiceKits FSKits ON FSKits.Pop = FSSvlans.Pop AND FSKits.Kit = FSSvlans.Kit
		WHERE 
			FSCvlans.Pop = @Pop 
			AND FSSvlans.IsActive = 1 
			AND FSCvlans.IsAvailable = 1
		ORDER BY 
			FSSvlans.[Priority], 
			FSSvlans.CreatedOnUtc DESC, 
			FSKits.CreatedOnUtc DESC, 
			FSCvlans.Cvlan

		IF @CvlanFound = 1
		BEGIN
			UPDATE FiberServiceCvlans
			SET IsAvailable = 0
			WHERE Pop = @Pop AND Kit = @Kit AND Svlan = @Svlan AND Cvlan = @Cvlan
		END

    COMMIT
		
	IF @CvlanFound = 0
	BEGIN
		SET @errorMessage = 'ERR_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_CVLANNOTAVAILABLE|No more available CVLAN to allocate.|' + @Pop
		RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END

	DECLARE @Stats AS TABLE (
		CvlanTotal INT,
		CvlanAvailable INT,
		CvlanPercantageUsage INT
	)

	INSERT INTO @Stats
    EXEC GetFiberServiceCvlanAvailabilityStats @Pop;

	SELECT @Kit AS Kit, @Svlan AS Svlan, @Cvlan AS Cvlan, [Stats].CvlanTotal, [Stats].CvlanAvailable, [Stats].CvlanPercantageUsage
	FROM @Stats [Stats]

END