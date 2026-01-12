USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceAdditionalServiceTypes')
    DROP PROCEDURE [dbo].[GetFiberServiceAdditionalServiceTypes]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceAdditionalServiceTypes]
AS
BEGIN

    SELECT
        FiberServiceAdditionalServiceTypeId,
        ProductCode,
        IsExtraBandwidth
    FROM FiberServiceAdditionalServiceTypes

END