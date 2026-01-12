USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceParentalControlSettings')
BEGIN

    CREATE TABLE FiberServiceParentalControlSettings
    (
        ParentalControlSettingId INT IDENTITY(1,1) NOT NULL,
        FiberServiceId INT NOT NULL,
        ParentalControlDnsServerId INT NULL,
        ParentalControlStatusId INT NOT NULL,
        RequestedOnUtc DATETIME NOT NULL,
        RequestedBy NVARCHAR(255) NOT NULL,
        UpdatedOnUtc DATETIME NOT NULL,
        IsProcessed BIT NOT NULL DEFAULT(0),
        IsRogue BIT NOT NULL DEFAULT(0),
        ProcessingId VARCHAR(255) NULL,
        ProcessingAttempt INT NOT NULL DEFAULT(0),
        ProcessingDetails NVARCHAR(MAX) NULL,
        RadiusRequest NVARCHAR(MAX) NULL,
        RadiusResponse NVARCHAR(MAX) NULL
    CONSTRAINT PK_FiberServiceParentalControlSettings PRIMARY KEY CLUSTERED (ParentalControlSettingId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceParentalControlSettings') AND [name] = 'FK_FiberServiceParentalControlSettings_FiberServices')
BEGIN
    ALTER TABLE FiberServiceParentalControlSettings WITH CHECK ADD CONSTRAINT FK_FiberServiceParentalControlSettings_FiberServices FOREIGN KEY(FiberServiceId)
    REFERENCES FiberServices (ServiceId)

    ALTER TABLE FiberServiceParentalControlSettings CHECK CONSTRAINT FK_FiberServiceParentalControlSettings_FiberServices
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceParentalControlSettings') AND [name] = 'FK_FiberServiceParentalControlSettings_FiberServiceParentalControlDnsServers')
BEGIN
    ALTER TABLE FiberServiceParentalControlSettings WITH CHECK ADD CONSTRAINT FK_FiberServiceParentalControlSettings_FiberServiceParentalControlDnsServers FOREIGN KEY(ParentalControlDnsServerId)
    REFERENCES FiberServiceParentalControlDnsServers (ParentalControlDnsServerId)

    ALTER TABLE FiberServiceParentalControlSettings CHECK CONSTRAINT FK_FiberServiceParentalControlSettings_FiberServiceParentalControlDnsServers
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceParentalControlSettings') AND [name] = 'FK_FiberServiceParentalControlSettings_ServiceStatuses')
BEGIN
    ALTER TABLE FiberServiceParentalControlSettings WITH CHECK ADD CONSTRAINT FK_FiberServiceParentalControlSettings_ServiceStatuses FOREIGN KEY(ParentalControlStatusId)
    REFERENCES ServiceStatuses (ServiceStatusID)

    ALTER TABLE FiberServiceParentalControlSettings CHECK CONSTRAINT FK_FiberServiceParentalControlSettings_ServiceStatuses
END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceParentalControlSettings') AND [name] = 'IX_FiberServiceParentalControlSettings_OnePendingAtTime')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceParentalControlSettings_OnePendingAtTime ON FiberServiceParentalControlSettings(FiberServiceId) WHERE IsProcessed = 0;
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceParentalControlSettings') AND [name] = 'IX_FiberServiceParentalControlSettings_ProcessingList')
BEGIN
    CREATE NONCLUSTERED INDEX IX_FiberServiceParentalControlSettings_ProcessingList ON FiberServiceParentalControlSettings(IsProcessed, RequestedOnUtc);
END