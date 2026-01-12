USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServicePriceListCode')
    DROP PROCEDURE [dbo].[SetFiberServicePriceListCode]
GO

CREATE PROCEDURE [dbo].[SetFiberServicePriceListCode]
(
    @ServiceId INT,
    @PriceListCode VARCHAR(50)
)
AS
BEGIN

    UPDATE FiberServices
    SET PriceListCode = @PriceListCode
    WHERE ServiceId = @ServiceId

END