USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'DeleteFiberCartSavedOfferConfigurations')
    DROP PROCEDURE [dbo].[DeleteFiberCartSavedOfferConfigurations]
GO

CREATE PROCEDURE [dbo].[DeleteFiberCartSavedOfferConfigurations]
(
    @ConfigurationSavedBeforeUtc DATETIME,
    @DeletedCount INT OUTPUT
)
AS
BEGIN

    DECLARE @configurationsToDelete TABLE (ConfigurationId INT)

    INSERT INTO @configurationsToDelete (
        ConfigurationId
    )
    SELECT
        ConfigurationId
    FROM FiberCartSavedOfferConfigurations
    WHERE SavedOnUtc < @ConfigurationSavedBeforeUtc

    BEGIN TRANSACTION

        DELETE OCE
        FROM FiberCartSavedOfferConfigurationEntries OCE
        JOIN @configurationsToDelete CTD ON CTD.ConfigurationId = OCE.ConfigurationId

        DELETE OC
        FROM FiberCartSavedOfferConfigurations OC
        JOIN @configurationsToDelete CTD ON CTD.ConfigurationId = OC.ConfigurationId

        SET @DeletedCount = @@ROWCOUNT

    COMMIT

END
