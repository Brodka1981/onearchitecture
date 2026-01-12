USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceIpAddressFree')
    DROP PROCEDURE [dbo].[SetFiberServiceIpAddressFree]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceIpAddressFree]
(
    @FiberServiceId INT,
    @IpAddressTypeId INT,
	@FreedOnUtc DATETIME
)
AS
BEGIN

    UPDATE FiberServiceIpAddresses
    SET FiberServiceId = NULL,
		FreedOnUtc = @FreedOnUtc
    WHERE FiberServiceId = @FiberServiceId AND (@IpAddressTypeId IS NULL OR IpAddressTypeId = @IpAddressTypeId)

END