USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceRevertedSddOrders')
BEGIN

    CREATE TABLE FiberServiceRevertedSddOrders
    (
        OrderId INT NOT NULL,
        FiberServiceId INT NOT NULL,
        Customer VARCHAR(620) NOT NULL,
        TotalWithVat MONEY NOT NULL,
        SuspensionDate DATETIME NOT NULL,
        DeactivationDate DATETIME NOT NULL,
        IsProcessed BIT NOT NULL DEFAULT(0),
        IsResolved BIT NOT NULL DEFAULT(0)
    CONSTRAINT PK_FiberServiceRevertedSddOrders PRIMARY KEY CLUSTERED (OrderId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceRevertedSddOrders') AND [name] = 'FK_FiberServiceRevertedSddOrders_FiberServices')
BEGIN
    ALTER TABLE FiberServiceRevertedSddOrders WITH CHECK ADD CONSTRAINT FK_FiberServiceRevertedSddOrders_FiberServices FOREIGN KEY(FiberServiceId)
    REFERENCES FiberServices (ServiceId)

    ALTER TABLE FiberServiceRevertedSddOrders CHECK CONSTRAINT FK_FiberServiceRevertedSddOrders_FiberServices
END