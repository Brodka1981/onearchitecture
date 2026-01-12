USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberCartSavedOfferConfigurationEntries')
BEGIN

    CREATE TABLE FiberCartSavedOfferConfigurationEntries
    (
        ConfigurationId INT NOT NULL,
        EntryKey VARCHAR(255) NOT NULL,
        EntryValue NVARCHAR(MAX)
    CONSTRAINT PK_FiberCartSavedOfferConfigurationEntries PRIMARY KEY CLUSTERED (ConfigurationId, EntryKey)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberCartSavedOfferConfigurationEntries') AND [name] = 'FK_FiberCartSavedOfferConfigurationEntries_FiberCartSavedOfferConfigurations')
BEGIN
    ALTER TABLE FiberCartSavedOfferConfigurationEntries WITH CHECK ADD CONSTRAINT FK_FiberCartSavedOfferConfigurationEntries_FiberCartSavedOfferConfigurations FOREIGN KEY(ConfigurationId)
    REFERENCES FiberCartSavedOfferConfigurations(ConfigurationId)

    ALTER TABLE FiberCartSavedOfferConfigurationEntries CHECK CONSTRAINT FK_FiberCartSavedOfferConfigurationEntries_FiberCartSavedOfferConfigurations
END
