USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberYoloCyberSecurityServices')
BEGIN

    CREATE TABLE FiberYoloCyberSecurityServices
    (
        AdditionalServiceId INT NOT NULL,
        ServiceNumber VARCHAR(50) NULL,
        SerialNumber1 NVARCHAR(255) NOT NULL,
        SerialNumber2 NVARCHAR(255) NULL,
        ServiceNumber2 VARCHAR(50) NULL
    CONSTRAINT PK_FiberYoloCyberSecurityServices PRIMARY KEY CLUSTERED (AdditionalServiceId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberYoloCyberSecurityServices') AND [name] = 'FK_FiberYoloCyberSecurityServices_FiberServiceAdditionalServices')
BEGIN
    ALTER TABLE FiberYoloCyberSecurityServices WITH CHECK ADD CONSTRAINT FK_FiberYoloCyberSecurityServices_FiberServiceAdditionalServices FOREIGN KEY(AdditionalServiceId)
    REFERENCES FiberServiceAdditionalServices (FiberServiceAdditionalServiceId)

    ALTER TABLE FiberYoloCyberSecurityServices CHECK CONSTRAINT FK_FiberYoloCyberSecurityServices_FiberServiceAdditionalServices
END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberYoloCyberSecurityServices') AND [name] = 'IX_FiberYoloCyberSecurityServices_ServiceNumber')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberYoloCyberSecurityServices_ServiceNumber ON FiberYoloCyberSecurityServices(ServiceNumber) WHERE ServiceNumber IS NOT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberYoloCyberSecurityServices') AND [name] = 'IX_FiberYoloCyberSecurityServices_ServiceNumber2')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberYoloCyberSecurityServices_ServiceNumber2 ON FiberYoloCyberSecurityServices(ServiceNumber2) WHERE ServiceNumber2 IS NOT NULL
END
