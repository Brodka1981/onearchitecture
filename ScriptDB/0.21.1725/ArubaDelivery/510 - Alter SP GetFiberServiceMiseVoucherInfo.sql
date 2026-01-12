USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceMiseVoucherInfo')
    DROP PROCEDURE [dbo].[GetFiberServiceMiseVoucherInfo]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceMiseVoucherInfo]
(
    @ServiceId INT
)
AS
BEGIN

    SELECT
        FS.MiseVoucherCode,
        FS.MiseVoucherRequestDate,
        FST.IsMise,
        FS.IsMiseProcessFinalized
    FROM FiberServices FS
    JOIN FiberServiceTypes FST ON FST.Id = FS.FiberServiceType
    WHERE ServiceId = @ServiceId

END