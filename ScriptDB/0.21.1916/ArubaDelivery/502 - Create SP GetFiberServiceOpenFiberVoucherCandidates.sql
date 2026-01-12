USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceOpenFiberVoucherCandidates')
    DROP PROCEDURE [dbo].[GetFiberServiceOpenFiberVoucherCandidates]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceOpenFiberVoucherCandidates]
(
    @MinLineActivationDate DATETIME,
    @MaxLineActivationDate DATETIME
)
AS
BEGIN

    DECLARE @openFiberWhiteArea2024VoucherTypeId INT = (SELECT FiberServiceVoucherTypeId FROM FiberServiceVoucherTypes WHERE Code = 'OpenFiberWhiteArea2024')

    SELECT
        FS.ServiceId,
        FS.ActivationIstatCode
    FROM FiberServiceWorkOrders WO
    JOIN FiberServices FS ON FS.ActivationWorkOrderId = WO.FiberServiceWorkOrderId
    LEFT JOIN FiberServiceVoucher V ON V.FiberServiceVoucherTypeId = @openFiberWhiteArea2024VoucherTypeId AND V.ServiceId = FS.ServiceId
    WHERE FS.AreaCode = 'CD'
        AND V.FiberServiceVoucherId IS NULL
        AND WO.CompletionDateUtc IS NOT NULL
        AND CAST(WO.CompletionDateUtc AS DATE) >= CAST(@MinLineActivationDate AS DATE) AND CAST(WO.CompletionDateUtc AS DATE) <= CAST(@MaxLineActivationDate AS DATE)

END