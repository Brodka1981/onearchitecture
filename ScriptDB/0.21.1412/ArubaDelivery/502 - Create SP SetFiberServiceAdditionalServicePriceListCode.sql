USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAdditionalServicePriceListCode')
    DROP PROCEDURE [dbo].[SetFiberServiceAdditionalServicePriceListCode]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAdditionalServicePriceListCode]
(
    @AdditionalServiceId INT,
    @PriceListCode VARCHAR(50)
)
AS
BEGIN

    UPDATE FiberServiceAdditionalServices
    SET PriceListCode = @PriceListCode
    WHERE FiberServiceAdditionalServiceId = @AdditionalServiceId

END