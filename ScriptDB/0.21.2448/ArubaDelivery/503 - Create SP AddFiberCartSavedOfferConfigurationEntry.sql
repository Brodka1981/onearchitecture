USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberCartSavedOfferConfigurationEntry')
    DROP PROCEDURE [dbo].[AddFiberCartSavedOfferConfigurationEntry]
GO

CREATE PROCEDURE [dbo].[AddFiberCartSavedOfferConfigurationEntry]
(
    @ConfigurationId INT,
    @EntryKey VARCHAR(255),
    @EntryValue NVARCHAR(MAX)
)
AS
BEGIN

    INSERT INTO FiberCartSavedOfferConfigurationEntries (
        ConfigurationId,
        EntryKey,
        EntryValue
    )
    VALUES (
        @ConfigurationId,
        @EntryKey,
        @EntryValue
    )

END
