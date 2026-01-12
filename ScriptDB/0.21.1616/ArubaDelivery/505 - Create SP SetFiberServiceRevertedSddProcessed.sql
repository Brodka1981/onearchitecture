USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceRevertedSddProcessed')
    DROP PROCEDURE [dbo].[SetFiberServiceRevertedSddProcessed]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceRevertedSddProcessed]
(
    @OrderId INT,
    @IsProcessed BIT
)
AS
BEGIN

    UPDATE FiberServiceRevertedSddOrders
    SET IsProcessed = @IsProcessed
    WHERE OrderId = @OrderId

END