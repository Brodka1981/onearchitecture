USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceAppliedExtraCosts')
    DROP PROCEDURE [dbo].[GetFiberServiceAppliedExtraCosts]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceAppliedExtraCosts]
(
    @ServiceId INT
)
AS
BEGIN

    SELECT
        FSAEC.FiberServiceExtraCostTypeId,
        FSECT.ProductCode,
        FSECT.ApplyDuration,
        FSAEC.IsCurrent,
        FSECT.IsAccountable,
        FSAEC.AppliedDuration
    FROM FiberServiceAppliedExtraCosts FSAEC
    INNER JOIN FiberServiceExtraCostTypes FSECT ON FSECT.FiberServiceExtraCostTypeId = FSAEC.FiberServiceExtraCostTypeId
    WHERE FSAEC.FiberServiceId = @ServiceId

END