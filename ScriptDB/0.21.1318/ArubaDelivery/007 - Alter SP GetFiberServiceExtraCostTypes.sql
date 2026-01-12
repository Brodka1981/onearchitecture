USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceExtraCostTypes')
    DROP PROCEDURE [dbo].[GetFiberServiceExtraCostTypes]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceExtraCostTypes]
AS
BEGIN

    SELECT
        FiberServiceExtraCostTypeId,
        ProductCode,
        ParentProductCode,
        ApplyDuration,
        IsAccountable
    FROM FiberServiceExtraCostTypes

END