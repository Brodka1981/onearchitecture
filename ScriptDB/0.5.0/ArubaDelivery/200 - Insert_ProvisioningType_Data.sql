SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

--PROVISIONING TYPES--

IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningTypes] WHERE [ProvisioningTypeID] = 1)
	INSERT INTO [dbo].[ProvisioningTypes] VALUES (1, 'Domain')
IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningTypes] WHERE [ProvisioningTypeID] = 2)
	INSERT INTO [dbo].[ProvisioningTypes] VALUES (2, 'WebHosting')
IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningTypes] WHERE [ProvisioningTypeID] = 3)
	INSERT INTO [dbo].[ProvisioningTypes] VALUES (3, 'DomainRedirect')
IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningTypes] WHERE [ProvisioningTypeID] = 4)
	INSERT INTO [dbo].[ProvisioningTypes] VALUES (4, 'DomainDNS')
IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningTypes] WHERE [ProvisioningTypeID] = 5)
	INSERT INTO [dbo].[ProvisioningTypes] VALUES (5, 'DomainPark')
IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningTypes] WHERE [ProvisioningTypeID] = 6)
	INSERT INTO [dbo].[ProvisioningTypes] VALUES (6, 'SSLCertificate')
IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningTypes] WHERE [ProvisioningTypeID] = 7)
	INSERT INTO [dbo].[ProvisioningTypes] VALUES (7, 'IPAddress')
IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningTypes] WHERE [ProvisioningTypeID] = 8)
	INSERT INTO [dbo].[ProvisioningTypes] VALUES (8, 'Mailbox')
IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningTypes] WHERE [ProvisioningTypeID] = 9)
	INSERT INTO [dbo].[ProvisioningTypes] VALUES (9, 'PECMailbox')
IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningTypes] WHERE [ProvisioningTypeID] = 10)
	INSERT INTO [dbo].[ProvisioningTypes] VALUES (10, 'PECDomainCertification')
IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningTypes] WHERE [ProvisioningTypeID] = 11)
	INSERT INTO [dbo].[ProvisioningTypes] VALUES (11, 'PECExternalDomainCertification')
IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningTypes] WHERE [ProvisioningTypeID] = 12)
	INSERT INTO [dbo].[ProvisioningTypes] VALUES (12, 'SQLServer')
IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningTypes] WHERE [ProvisioningTypeID] = 13)
	INSERT INTO [dbo].[ProvisioningTypes] VALUES (13, 'MySQL')


COMMIT
GO