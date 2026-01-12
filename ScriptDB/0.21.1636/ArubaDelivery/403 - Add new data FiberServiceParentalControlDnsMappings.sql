USE [ArubaDelivery]
GO


-- FiberServiceParentalControlDnsMappings

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 1 AND ParentalControlFilterId = 1)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (1, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 2 AND ParentalControlFilterId = 2)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (2, 2)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 3 AND ParentalControlFilterId = 1)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (3, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 3 AND ParentalControlFilterId = 2)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (3, 2)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 4 AND ParentalControlFilterId = 3)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (4, 3)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 5 AND ParentalControlFilterId = 1)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (5, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 5 AND ParentalControlFilterId = 3)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (5, 3)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 6 AND ParentalControlFilterId = 2)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (6, 2)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 6 AND ParentalControlFilterId = 3)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (6, 3)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 7 AND ParentalControlFilterId = 1)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (7, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 7 AND ParentalControlFilterId = 2)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (7, 2)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 7 AND ParentalControlFilterId = 3)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (7, 3)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 8 AND ParentalControlFilterId = 4)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (8, 4)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 9 AND ParentalControlFilterId = 1)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (9, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 9 AND ParentalControlFilterId = 4)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (9, 4)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 10 AND ParentalControlFilterId = 2)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (10, 2)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 10 AND ParentalControlFilterId = 4)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (10, 4)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 11 AND ParentalControlFilterId = 1)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (11, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 11 AND ParentalControlFilterId = 2)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (11, 2)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 11 AND ParentalControlFilterId = 4)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (11, 4)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 12 AND ParentalControlFilterId = 3)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (12, 3)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 12 AND ParentalControlFilterId = 4)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (12, 4)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 13 AND ParentalControlFilterId = 1)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (13, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 13 AND ParentalControlFilterId = 3)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (13, 3)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 13 AND ParentalControlFilterId = 4)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (13, 4)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 14 AND ParentalControlFilterId = 2)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (14, 2)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 14 AND ParentalControlFilterId = 3)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (14, 3)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 14 AND ParentalControlFilterId = 4)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (14, 4)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 15 AND ParentalControlFilterId = 1)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (15, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 15 AND ParentalControlFilterId = 2)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (15, 2)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 15 AND ParentalControlFilterId = 3)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (15, 3)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlDnsMappings WHERE ParentalControlDnsServerId = 15 AND ParentalControlFilterId = 4)
BEGIN
    INSERT INTO FiberServiceParentalControlDnsMappings(ParentalControlDnsServerId, ParentalControlFilterId)
    VALUES (15, 4)
END