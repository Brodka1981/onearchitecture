USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceStaticIpv6AdditionalService')
    DROP PROCEDURE [dbo].[SetFiberServiceStaticIpv6AdditionalService]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceStaticIpv6AdditionalService]
(
    @FiberServiceId INT,
	@AdditionalServiceId INT
)
AS
BEGIN

    UPDATE FiberServices
	SET StaticIpv6AdditionalServiceId = @AdditionalServiceId
	WHERE ServiceId = @FiberServiceId

END
