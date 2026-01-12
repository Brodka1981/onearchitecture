USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceCvlanAvailabilityStats')
    DROP PROCEDURE [dbo].[GetFiberServiceCvlanAvailabilityStats]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceCvlanAvailabilityStats]
(	
	@Pop VARCHAR(100)
)
AS
BEGIN

    IF 1 != 1
    BEGIN
        SELECT 
            CAST(NULL AS INT) Total,
            CAST(NULL AS INT) Available,
            CAST(NULL AS INT) PercantageUsage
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
	
	IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = @Pop AND IsActive = 1)
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_SVLANNOTACTIVE|Specified POP does not have active SVLAN.|' + @Pop
        RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END

    DECLARE @CvlanCount INT = 4093

    DECLARE @Total INT
    DECLARE @Available INT
    DECLARE @PercantageUsage INT

    SELECT @Total = COUNT(1) * @CvlanCount
    FROM FiberServiceSvlans
    WHERE Pop = @Pop AND IsActive = 1
	
    SELECT @Available = COUNT(1)
    FROM FiberServiceCvlans FSCvlans
	JOIN FiberServiceSvlans FSSvlans ON FSSvlans.Pop = FSCvlans.Pop AND FSSvlans.Kit = FSCvlans.Kit AND FSSvlans.Svlan = FSCvlans.Svlan
    WHERE FSSvlans.Pop = @Pop AND FSSvlans.IsActive = 1 AND FSCvlans.IsAvailable = 1

    SELECT @PercantageUsage = (@Total - @Available) * 100 / @Total

	SELECT @Total AS Total, @Available AS Available, @PercantageUsage AS PercantageUsage

END