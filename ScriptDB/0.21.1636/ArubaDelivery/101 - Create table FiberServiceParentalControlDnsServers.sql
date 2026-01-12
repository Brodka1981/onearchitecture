USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceParentalControlDnsServers')
BEGIN

    CREATE TABLE FiberServiceParentalControlDnsServers
    (
        ParentalControlDnsServerId INT NOT NULL,
        [Name] NVARCHAR(50) NOT NULL,
        PrimaryIpv4Address VARCHAR(50) NOT NULL,
        SecondaryIpv4Address VARCHAR(50) NOT NULL,
        PrimaryIpv6Address VARCHAR(50) NOT NULL,
        SecondaryIpv6Address VARCHAR(50) NOT NULL
    CONSTRAINT PK_FiberServiceParentalControlDnsServers PRIMARY KEY CLUSTERED (ParentalControlDnsServerId ASC)
    )

END