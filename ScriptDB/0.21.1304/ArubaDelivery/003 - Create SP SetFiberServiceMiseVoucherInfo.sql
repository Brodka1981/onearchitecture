USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceMiseVoucherInfo')
    DROP PROCEDURE [dbo].[SetFiberServiceMiseVoucherInfo]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceMiseVoucherInfo]
(
    @ServiceId INT,
    @Code NVARCHAR(255),
    @RequestDate DATETIME
)
AS
BEGIN

    UPDATE FiberServices
    SET MiseVoucherCode = @Code,
        MiseVoucherRequestDate = @RequestDate
    WHERE ServiceId = @ServiceId

END