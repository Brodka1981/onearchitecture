USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberYoloHomeAssistanceServices')
BEGIN

    CREATE TABLE FiberYoloHomeAssistanceServices
    (
        AdditionalServiceId INT NOT NULL,
        ServiceNumber VARCHAR(50) NULL,
        EgonAddressId BIGINT NOT NULL,
        ProvinceCode VARCHAR(5) NOT NULL,
        ZipCode VARCHAR(5) NOT NULL,
        CityName VARCHAR(50) NOT NULL,
        AddressName VARCHAR(150) NOT NULL,
        AddressNumber VARCHAR(20) NOT NULL,
        AddressNumberExtension VARCHAR(20)
    CONSTRAINT PK_FiberYoloHomeAssistanceServices PRIMARY KEY CLUSTERED (AdditionalServiceId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberYoloHomeAssistanceServices') AND [name] = 'FK_FiberYoloHomeAssistanceServices_FiberServiceAdditionalServices')
BEGIN
    ALTER TABLE FiberYoloHomeAssistanceServices WITH CHECK ADD CONSTRAINT FK_FiberYoloHomeAssistanceServices_FiberServiceAdditionalServices FOREIGN KEY(AdditionalServiceId)
    REFERENCES FiberServiceAdditionalServices (FiberServiceAdditionalServiceId)

    ALTER TABLE FiberYoloHomeAssistanceServices CHECK CONSTRAINT FK_FiberYoloHomeAssistanceServices_FiberServiceAdditionalServices
END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberYoloHomeAssistanceServices') AND [name] = 'IX_FiberYoloHomeAssistanceServices_ServiceNumber')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberYoloHomeAssistanceServices_ServiceNumber ON FiberYoloHomeAssistanceServices(ServiceNumber) WHERE ServiceNumber IS NOT NULL
END