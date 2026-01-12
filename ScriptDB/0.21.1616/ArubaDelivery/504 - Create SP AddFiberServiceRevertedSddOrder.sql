USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberServiceRevertedSddOrder')
    DROP PROCEDURE [dbo].[AddFiberServiceRevertedSddOrder]
GO

CREATE PROCEDURE [dbo].[AddFiberServiceRevertedSddOrder]
(
    @OrderId INT,
    @ServiceId INT,
    @Customer VARCHAR(620),
    @TotalWithVat MONEY,
    @SuspensionDate DATETIME,
    @DeactivationDate DATETIME
)
AS
BEGIN

    INSERT INTO FiberServiceRevertedSddOrders (
        OrderId,
        FiberServiceId,
        Customer,
        TotalWithVat,
        SuspensionDate,
        DeactivationDate
    )
    VALUES (
        @OrderId,
        @ServiceId,
        @Customer,
        @TotalWithVat,
        @SuspensionDate,
        @DeactivationDate
    )

END