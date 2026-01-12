USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberCartSavedOfferConfiguration')
    DROP PROCEDURE [dbo].[AddFiberCartSavedOfferConfiguration]
GO

CREATE PROCEDURE [dbo].[AddFiberCartSavedOfferConfiguration]
(
    @ConfigurationCode VARCHAR(100),
    @AddedConfigurationId INT OUTPUT
)
AS
BEGIN

    INSERT INTO FiberCartSavedOfferConfigurations (
        ConfigurationCode,
        SavedOnUtc
    )
    VALUES (
        @ConfigurationCode,
        GETUTCDATE()
    )

    SELECT @AddedConfigurationId = SCOPE_IDENTITY();

END
