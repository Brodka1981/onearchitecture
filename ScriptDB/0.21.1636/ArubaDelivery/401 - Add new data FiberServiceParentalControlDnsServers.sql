USE [ArubaDelivery]
GO


-- FiberServiceParentalControlDnsServers

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 1)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (1, 'dnsfilter01', '62.149.190.209', '217.61.33.97', '2a00:6d40:2:2094::10:1', '2a00:6d42:3:201e::10:1')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 2)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (2, 'dnsfilter02', '62.149.190.210', '217.61.33.98', '2a00:6d40:2:2094::10:2', '2a00:6d42:3:201e::10:2')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 3)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (3, 'dnsfilter03', '62.149.190.211', '217.61.33.99', '2a00:6d40:2:2094::10:3', '2a00:6d42:3:201e::10:3')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 4)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (4, 'dnsfilter04', '62.149.190.212', '217.61.33.100', '2a00:6d40:2:2094::10:4', '2a00:6d42:3:201e::10:4')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 5)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (5, 'dnsfilter05', '62.149.190.213', '217.61.33.101', '2a00:6d40:2:2094::10:5', '2a00:6d42:3:201e::10:5')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 6)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (6, 'dnsfilter06', '62.149.190.214', '217.61.33.102', '2a00:6d40:2:2094::10:6', '2a00:6d42:3:201e::10:6')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 7)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (7, 'dnsfilter07', '62.149.190.215', '217.61.33.103', '2a00:6d40:2:2094::10:7', '2a00:6d42:3:201e::10:7')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 8)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (8, 'dnsfilter08', '62.149.190.216', '217.61.33.104', '2a00:6d40:2:2094::10:8', '2a00:6d42:3:201e::10:8')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 9)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (9, 'dnsfilter09', '62.149.190.217', '217.61.33.105', '2a00:6d40:2:2094::10:9', '2a00:6d42:3:201e::10:9')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 10)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (10, 'dnsfilter10', '62.149.190.218', '217.61.33.106', '2a00:6d40:2:2094::10:a', '2a00:6d42:3:201e::10:a')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 11)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (11, 'dnsfilter11', '62.149.190.219', '217.61.33.107', '2a00:6d40:2:2094::10:b', '2a00:6d42:3:201e::10:b')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 12)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (12, 'dnsfilter12', '62.149.190.220', '217.61.33.108', '2a00:6d40:2:2094::10:c', '2a00:6d42:3:201e::10:c')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 13)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (13, 'dnsfilter13', '62.149.190.221', '217.61.33.109', '2a00:6d40:2:2094::10:d', '2a00:6d42:3:201e::10:d')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 14)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (14, 'dnsfilter14', '62.149.190.222', '217.61.33.110', '2a00:6d40:2:2094::10:e', '2a00:6d42:3:201e::10:e')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsServers WHERE ParentalControlDnsServerId = 15)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsServers(ParentalControlDnsServerId, [Name], PrimaryIpv4Address, SecondaryIpv4Address, PrimaryIpv6Address, SecondaryIpv6Address)
    VALUES (15, 'dnsfilter15', '62.149.190.223', '217.61.33.111', '2a00:6d40:2:2094::10:f', '2a00:6d42:3:201e::10:f')
END