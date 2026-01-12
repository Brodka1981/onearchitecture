USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberCartSavedOfferConfigurations')
BEGIN

    CREATE TABLE FiberCartSavedOfferConfigurations
    (
        ConfigurationId INT IDENTITY(1,1) NOT NULL,
        ConfigurationCode VARCHAR(100) COLLATE Latin1_General_CS_AS NOT NULL,
        SavedOnUtc DATETIME NOT NULL
    CONSTRAINT PK_FiberCartSavedOfferConfigurations PRIMARY KEY CLUSTERED (ConfigurationId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberCartSavedOfferConfigurations') AND [name] = 'IX_FiberCartSavedOfferConfigurations_ConfigurationCode')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberCartSavedOfferConfigurations_ConfigurationCode ON FiberCartSavedOfferConfigurations(ConfigurationCode)
END
