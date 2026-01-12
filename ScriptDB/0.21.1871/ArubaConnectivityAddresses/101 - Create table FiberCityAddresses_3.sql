USE ArubaConnectivityAddresses
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE N'FiberCityAddresses_3_%')
BEGIN

    CREATE TABLE FiberCityAddresses_3_initial
    (
        Id INT IDENTITY(1,1) NOT NULL,
        IstatCityId INT NULL,
        EGONAddressId BIGINT NULL,
        AddressPlaceName VARCHAR(50) NULL,
        AddressName VARCHAR(200) NULL
    CONSTRAINT PK_FiberCityAddresses_3_initial PRIMARY KEY CLUSTERED (Id ASC)
    )

END

IF NOT EXISTS (SELECT 1 FROM sys.synonyms WHERE [name] = 'FiberCityAddresses_3') AND EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberCityAddresses_3_initial')
BEGIN
    CREATE SYNONYM FiberCityAddresses_3 FOR FiberCityAddresses_3_initial
END