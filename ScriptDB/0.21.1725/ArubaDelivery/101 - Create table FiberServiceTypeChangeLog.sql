USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceTypeChangeLog')
BEGIN

    CREATE TABLE FiberServiceTypeChangeLog
    (
        ChangeLogId INT IDENTITY(1,1) NOT NULL,
        FiberServiceId INT NOT NULL,
        SourceServiceTypeId INT NOT NULL,
        DestinationServiceTypeId INT NOT NULL,
        ChangedOnUtc DATETIME NOT NULL,
        ChangedBy NVARCHAR(255) NOT NULL
    CONSTRAINT PK_FiberServiceTypeChangeLog PRIMARY KEY CLUSTERED (ChangeLogId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceTypeChangeLog') AND [name] = 'FK_FiberServiceTypeChangeLog_FiberServices')
BEGIN
    ALTER TABLE FiberServiceTypeChangeLog WITH CHECK ADD CONSTRAINT FK_FiberServiceTypeChangeLog_FiberServices FOREIGN KEY(FiberServiceId)
    REFERENCES FiberServices (ServiceId)

    ALTER TABLE FiberServiceTypeChangeLog CHECK CONSTRAINT FK_FiberServiceTypeChangeLog_FiberServices
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceTypeChangeLog') AND [name] = 'FK_FiberServiceTypeChangeLog_SourceServiceType')
BEGIN
    ALTER TABLE FiberServiceTypeChangeLog WITH CHECK ADD CONSTRAINT FK_FiberServiceTypeChangeLog_SourceServiceType FOREIGN KEY(SourceServiceTypeId)
    REFERENCES FiberServiceTypes (Id)

    ALTER TABLE FiberServiceTypeChangeLog CHECK CONSTRAINT FK_FiberServiceTypeChangeLog_SourceServiceType
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceTypeChangeLog') AND [name] = 'FK_FiberServiceTypeChangeLog_DestinationServiceType')
BEGIN
    ALTER TABLE FiberServiceTypeChangeLog WITH CHECK ADD CONSTRAINT FK_FiberServiceTypeChangeLog_DestinationServiceType FOREIGN KEY(DestinationServiceTypeId)
    REFERENCES FiberServiceTypes (Id)

    ALTER TABLE FiberServiceTypeChangeLog CHECK CONSTRAINT FK_FiberServiceTypeChangeLog_DestinationServiceType
END