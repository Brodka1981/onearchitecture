USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceStaticIpv4AdditionalService')
    DROP PROCEDURE [dbo].[SetFiberServiceStaticIpv4AdditionalService]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceStaticIpv4AdditionalService]
(
    @FiberServiceId INT,
	@AdditionalServiceId INT
)
AS
BEGIN

    UPDATE FiberServices
	SET StaticIpv4AdditionalServiceId = @AdditionalServiceId
	WHERE ServiceId = @FiberServiceId

END
