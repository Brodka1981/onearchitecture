USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceIpAddresses')
	DROP PROCEDURE [dbo].[GetFiberServiceIpAddresses]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceIpAddresses]
(
	@FiberServiceId INT
)
AS
BEGIN

	SELECT
		IpAddressTypeId,
		IpAddress
	FROM FiberServiceIpAddresses WITH (NOLOCK)
	WHERE FiberServiceId = @FiberServiceId

END