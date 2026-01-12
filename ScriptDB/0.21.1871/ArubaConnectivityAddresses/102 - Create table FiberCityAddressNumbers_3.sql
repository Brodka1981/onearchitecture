USE ArubaConnectivityAddresses
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE N'FiberCityAddressNumbers_3_%')
BEGIN

    CREATE TABLE FiberCityAddressNumbers_3_initial
    (
        Id INT IDENTITY(1,1) NOT NULL,
        EGONAddressId BIGINT NULL,
        EGONAddressNumberId BIGINT NULL,
        AddressNumber VARCHAR(50) NULL,
        BuildingId VARCHAR(200) NULL,
        BuildingStateId INT NULL,
        POP VARCHAR(50) NULL,
        AreaId INT NULL,
    CONSTRAINT PK_FiberCityAddressNumbers_3_initial PRIMARY KEY CLUSTERED (Id ASC)
    )

END

IF NOT EXISTS (SELECT 1 FROM sys.synonyms WHERE [name] = 'FiberCityAddressNumbers_3') AND EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberCityAddressNumbers_3_initial')
BEGIN
    CREATE SYNONYM FiberCityAddressNumbers_3 FOR FiberCityAddressNumbers_3_initial
END