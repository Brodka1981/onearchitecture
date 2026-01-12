USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceSuspensionReasons')
BEGIN

    CREATE TABLE FiberServiceSuspensionReasons
    (
        FiberServiceSuspensionReasonId INT NOT NULL,
        [Name] NVARCHAR(50)
    CONSTRAINT PK_FiberServiceSuspensionReasons PRIMARY KEY CLUSTERED (FiberServiceSuspensionReasonId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM FiberServiceSuspensionReasons WHERE [Name] = 'Expiration')
BEGIN
    INSERT INTO FiberServiceSuspensionReasons(FiberServiceSuspensionReasonId, [Name])
    VALUES (1, 'Expiration')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSuspensionReasons WHERE [Name] = 'RevertedSddPayment')
BEGIN
    INSERT INTO FiberServiceSuspensionReasons(FiberServiceSuspensionReasonId, [Name])
    VALUES (2, 'RevertedSddPayment')
END