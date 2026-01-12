USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceCvlanFree')
    DROP PROCEDURE [dbo].[SetFiberServiceCvlanFree]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceCvlanFree]
(	
	@Pop VARCHAR(100),
	@Kit VARCHAR(100),
    @Svlan INT,
    @Cvlan INT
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

	IF @Cvlan IS NULL
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_CVLANNOTSPECIFIED|No CVLAN specified.'
        RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END

	IF NOT EXISTS (SELECT 1 FROM FiberServiceCvlans WHERE Pop = @Pop AND Kit = @Kit AND Svlan = @Svlan AND Cvlan = @Cvlan)
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_CVLANNOTEXIST|Specified CVLAN does not exist.|' + @Pop + '|' + @Kit + '|' + CAST(@Svlan AS NVARCHAR(100)) + '|' + CAST(@Cvlan AS NVARCHAR(100))
        RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END

    UPDATE FiberServiceCvlans
    SET IsAvailable = 1
    WHERE Pop = @Pop AND Kit = @Kit AND Svlan = @Svlan AND Cvlan = @Cvlan

END