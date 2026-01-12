USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceRevertedSddResolved')
    DROP PROCEDURE [dbo].[SetFiberServiceRevertedSddResolved]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceRevertedSddResolved]
(
    @OrderId INT
)
AS
BEGIN

    UPDATE FiberServiceRevertedSddOrders
    SET IsResolved = 1
    WHERE OrderId = @OrderId

END