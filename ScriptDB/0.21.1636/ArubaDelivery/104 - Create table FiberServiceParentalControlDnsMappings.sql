USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceParentalControlDnsMappings')
BEGIN

    CREATE TABLE FiberServiceParentalControlDnsMappings
    (
        ParentalControlDnsServerId INT NOT NULL,
        ParentalControlFilterId INT NOT NULL,
    CONSTRAINT PK_FiberServiceParentalControlDnsMappings PRIMARY KEY CLUSTERED (ParentalControlDnsServerId, ParentalControlFilterId)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceParentalControlDnsMappings') AND [name] = 'FK_FiberServiceParentalControlDnsMappings_FiberServiceParentalControlDnsServers')
BEGIN
    ALTER TABLE FiberServiceParentalControlDnsMappings WITH CHECK ADD CONSTRAINT FK_FiberServiceParentalControlDnsMappings_FiberServiceParentalControlDnsServers FOREIGN KEY(ParentalControlDnsServerId)
    REFERENCES FiberServiceParentalControlDnsServers (ParentalControlDnsServerId)

    ALTER TABLE FiberServiceParentalControlDnsMappings CHECK CONSTRAINT FK_FiberServiceParentalControlDnsMappings_FiberServiceParentalControlDnsServers
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceParentalControlDnsMappings') AND [name] = 'FK_FiberServiceParentalControlDnsMappings_FiberServiceParentalControlFilters')
BEGIN
    ALTER TABLE FiberServiceParentalControlDnsMappings WITH CHECK ADD CONSTRAINT FK_FiberServiceParentalControlDnsMappings_FiberServiceParentalControlFilters FOREIGN KEY(ParentalControlFilterId)
    REFERENCES FiberServiceParentalControlFilters (ParentalControlFilterId)

    ALTER TABLE FiberServiceParentalControlDnsMappings CHECK CONSTRAINT FK_FiberServiceParentalControlDnsMappings_FiberServiceParentalControlFilters
END