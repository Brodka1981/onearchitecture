USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberCartSavedOfferConfiguration')
    DROP PROCEDURE [dbo].[GetFiberCartSavedOfferConfiguration]
GO

CREATE PROCEDURE [dbo].[GetFiberCartSavedOfferConfiguration]
(
    @ConfigurationCode VARCHAR(100)
)
AS
BEGIN

    SELECT
        OC.ConfigurationId,
        OC.ConfigurationCode,
        OC.SavedOnUtc,
        OCE.EntryKey,
        OCE.EntryValue
    FROM FiberCartSavedOfferConfigurations OC
    LEFT JOIN FiberCartSavedOfferConfigurationEntries OCE ON OCE.ConfigurationId = OC.ConfigurationId
    WHERE OC.ConfigurationCode = (@ConfigurationCode COLLATE Latin1_General_CS_AS)

END
