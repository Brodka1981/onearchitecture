USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceParentalControlDnsServers')
    DROP PROCEDURE [dbo].[GetFiberServiceParentalControlDnsServers]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceParentalControlDnsServers]
AS
BEGIN

    SELECT
        PCDS.ParentalControlDnsServerId,
        PCDS.PrimaryIpv4Address,
        PCDS.SecondaryIpv4Address,
        PCDS.PrimaryIpv6Address,
        PCDS.SecondaryIpv6Address,
        PCDM.ParentalControlFilterId
    FROM FiberServiceParentalControlDnsServers PCDS
    LEFT JOIN FiberServiceParentalControlDnsMappings PCDM ON PCDM.ParentalControlDnsServerId = PCDS.ParentalControlDnsServerId

END