SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClassesOfService_ProvisioningTypes]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClassesOfService]'))
	ALTER TABLE [dbo].[ClassesOfService]  WITH CHECK ADD  CONSTRAINT [FK_ClassesOfService_ProvisioningTypes] FOREIGN KEY([ProvisioningTypeID]) REFERENCES [dbo].[ProvisioningTypes] ([ProvisioningTypeID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClassesOfService_ProvisioningTypes]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClassesOfService]'))
	ALTER TABLE [dbo].[ClassesOfService] CHECK CONSTRAINT [FK_ClassesOfService_ProvisioningTypes]
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_DnsServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[DnsServices]'))
	ALTER TABLE [dbo].[DnsServices]  WITH CHECK ADD  CONSTRAINT [FK_DnsServices_Services] FOREIGN KEY([ServiceID]) REFERENCES [dbo].[Services] ([ServiceID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_DnsServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[DnsServices]'))
	ALTER TABLE [dbo].[DnsServices] CHECK CONSTRAINT [FK_DnsServices_Services]
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_DomainCertificationServices_DomainCertificationTypes]') AND parent_object_id = OBJECT_ID(N'[dbo].[DomainCertificationServices]'))
	ALTER TABLE [dbo].[DomainCertificationServices]  WITH CHECK ADD  CONSTRAINT [FK_DomainCertificationServices_DomainCertificationTypes] FOREIGN KEY([DomainCertificationTypeID]) REFERENCES [dbo].[DomainCertificationTypes] ([DomainCertificationTypeID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_DomainCertificationServices_DomainCertificationTypes]') AND parent_object_id = OBJECT_ID(N'[dbo].[DomainCertificationServices]'))
	ALTER TABLE [dbo].[DomainCertificationServices] CHECK CONSTRAINT [FK_DomainCertificationServices_DomainCertificationTypes]
GO
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_DomainCertificationServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[DomainCertificationServices]'))
	ALTER TABLE [dbo].[DomainCertificationServices]  WITH CHECK ADD  CONSTRAINT [FK_DomainCertificationServices_Services] FOREIGN KEY([ServiceID]) REFERENCES [dbo].[Services] ([ServiceID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_DomainCertificationServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[DomainCertificationServices]'))
	ALTER TABLE [dbo].[DomainCertificationServices] CHECK CONSTRAINT [FK_DomainCertificationServices_Services]
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_DomainServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[DomainServices]'))
	ALTER TABLE [dbo].[DomainServices]  WITH CHECK ADD  CONSTRAINT [FK_DomainServices_Services] FOREIGN KEY([ServiceID]) REFERENCES [dbo].[Services] ([ServiceID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_DomainServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[DomainServices]'))
	ALTER TABLE [dbo].[DomainServices] CHECK CONSTRAINT [FK_DomainServices_Services]
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_HostingServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[HostingServices]'))
	ALTER TABLE [dbo].[HostingServices]  WITH CHECK ADD  CONSTRAINT [FK_HostingServices_Services] FOREIGN KEY([ServiceID]) REFERENCES [dbo].[Services] ([ServiceID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_HostingServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[HostingServices]'))
	ALTER TABLE [dbo].[HostingServices] CHECK CONSTRAINT [FK_HostingServices_Services]
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MailboxServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[MailboxServices]'))
	ALTER TABLE [dbo].[MailboxServices]  WITH CHECK ADD  CONSTRAINT [FK_MailboxServices_Services] FOREIGN KEY([ServiceID]) REFERENCES [dbo].[Services] ([ServiceID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MailboxServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[MailboxServices]'))
	ALTER TABLE [dbo].[MailboxServices] CHECK CONSTRAINT [FK_MailboxServices_Services]
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MySqlDBServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[MySqlDBServices]'))
	ALTER TABLE [dbo].[MySqlDBServices]  WITH CHECK ADD  CONSTRAINT [FK_MySqlDBServices_Services] FOREIGN KEY([ServiceID]) REFERENCES [dbo].[Services] ([ServiceID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MySqlDBServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[MySqlDBServices]'))
	ALTER TABLE [dbo].[MySqlDBServices] CHECK CONSTRAINT [FK_MySqlDBServices_Services]
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_PECMailboxServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[PECMailboxServices]'))
	ALTER TABLE [dbo].[PECMailboxServices]  WITH CHECK ADD  CONSTRAINT [FK_PECMailboxServices_Services] FOREIGN KEY([ServiceID]) REFERENCES [dbo].[Services] ([ServiceID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_PECMailboxServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[PECMailboxServices]'))
	ALTER TABLE [dbo].[PECMailboxServices] CHECK CONSTRAINT [FK_PECMailboxServices_Services]
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_RedirectServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[RedirectServices]'))
	ALTER TABLE [dbo].[RedirectServices]  WITH CHECK ADD  CONSTRAINT [FK_RedirectServices_Services] FOREIGN KEY([ServiceID]) REFERENCES [dbo].[Services] ([ServiceID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_RedirectServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[RedirectServices]'))
	ALTER TABLE [dbo].[RedirectServices] CHECK CONSTRAINT [FK_RedirectServices_Services]
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_SqlServerDBServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[SqlServerDBServices]'))
	ALTER TABLE [dbo].[SqlServerDBServices]  WITH CHECK ADD  CONSTRAINT [FK_SqlServerDBServices_Services] FOREIGN KEY([ServiceID]) REFERENCES [dbo].[Services] ([ServiceID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_SqlServerDBServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[SqlServerDBServices]'))
	ALTER TABLE [dbo].[SqlServerDBServices] CHECK CONSTRAINT [FK_SqlServerDBServices_Services]
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Services_ClassesOfService]') AND parent_object_id = OBJECT_ID(N'[dbo].[Services]'))
	ALTER TABLE [dbo].[Services]  WITH CHECK ADD  CONSTRAINT [FK_Services_ClassesOfService] FOREIGN KEY([ClassOfServiceID]) REFERENCES [dbo].[ClassesOfService] ([ClassOfServiceID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Services_ClassesOfService]') AND parent_object_id = OBJECT_ID(N'[dbo].[Services]'))
	ALTER TABLE [dbo].[Services] CHECK CONSTRAINT [FK_Services_ClassesOfService]
GO
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Services_ProvisioningTypes]') AND parent_object_id = OBJECT_ID(N'[dbo].[Services]'))
	ALTER TABLE [dbo].[Services]  WITH CHECK ADD  CONSTRAINT [FK_Services_ProvisioningTypes] FOREIGN KEY([ProvisioningTypeID]) REFERENCES [dbo].[ProvisioningTypes] ([ProvisioningTypeID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Services_ProvisioningTypes]') AND parent_object_id = OBJECT_ID(N'[dbo].[Services]'))
	ALTER TABLE [dbo].[Services] CHECK CONSTRAINT [FK_Services_ProvisioningTypes]
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Services_ServiceStatuses]') AND parent_object_id = OBJECT_ID(N'[dbo].[Services]'))
	ALTER TABLE [dbo].[Services]  WITH CHECK ADD  CONSTRAINT [FK_Services_ServiceStatuses] FOREIGN KEY([ServiceStatusID]) REFERENCES [dbo].[ServiceStatuses] ([ServiceStatusID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Services_ServiceStatuses]') AND parent_object_id = OBJECT_ID(N'[dbo].[Services]'))
	ALTER TABLE [dbo].[Services] CHECK CONSTRAINT [FK_Services_ServiceStatuses]
GO

COMMIT
GO