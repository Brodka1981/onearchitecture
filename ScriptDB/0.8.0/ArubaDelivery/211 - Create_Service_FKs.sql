SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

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

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_SslCertificateServices]') AND parent_object_id = OBJECT_ID(N'[dbo].[SslCertificateServices]'))
	ALTER TABLE [dbo].[SslCertificateServices]  WITH CHECK ADD  CONSTRAINT [FK_SslCertificateServices] FOREIGN KEY([ServiceID]) REFERENCES [dbo].[Services] ([ServiceID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_SslCertificateServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[SslCertificateServices]'))
	ALTER TABLE [dbo].[SslCertificateServices] CHECK CONSTRAINT [FK_SslCertificateServices_Services]
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_SslCertificateInstallServices]') AND parent_object_id = OBJECT_ID(N'[dbo].[SslCertificateInstallServices]'))
	ALTER TABLE [dbo].[SslCertificateInstallServices]  WITH CHECK ADD  CONSTRAINT [FK_SslCertificateInstallServices] FOREIGN KEY([ServiceID]) REFERENCES [dbo].[Services] ([ServiceID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_SslCertificateInstallServices_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[SslCertificateInstallServices]'))
	ALTER TABLE [dbo].[SslCertificateInstallServices] CHECK CONSTRAINT [FK_SslCertificateInstallServices_Services]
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

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Services_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[Services]'))
	ALTER TABLE [dbo].[Services]  WITH CHECK ADD  CONSTRAINT FK_Services_Services FOREIGN KEY([ParentServiceID]) REFERENCES [dbo].Services ([ServiceID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Services_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[Services]'))
	ALTER TABLE [dbo].[Services] CHECK CONSTRAINT FK_Services_Services
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_SslCertificateInstallServicesStatusID]') AND parent_object_id = OBJECT_ID(N'[dbo].[SslCertificateInstallServices]'))
	ALTER TABLE [dbo].[SslCertificateInstallServices]  WITH CHECK ADD  CONSTRAINT [FK_SslCertificateInstallServicesStatusID] FOREIGN KEY([SslCertificateInstallServiceStatusID]) REFERENCES [dbo].[SslCertificateInstallServiceStatuses] ([SslCertificateInstallServiceStatusID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_SslCertificateInstallServicesStatusID]') AND parent_object_id = OBJECT_ID(N'[dbo].[SslCertificateInstallServices]'))
	ALTER TABLE [dbo].[SslCertificateInstallServices] CHECK CONSTRAINT [FK_SslCertificateInstallServicesStatusID]
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_SslCertificateServicesStatusID]') AND parent_object_id = OBJECT_ID(N'[dbo].[SslCertificateServices]'))
	ALTER TABLE [dbo].[SslCertificateServices]  WITH CHECK ADD  CONSTRAINT [FK_SslCertificateServicesStatusID] FOREIGN KEY([SslCertificateServiceStatusID]) REFERENCES [dbo].[SslCertificateServiceStatuses] ([SslCertificateServiceStatusID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_SslCertificateServicesStatusID]') AND parent_object_id = OBJECT_ID(N'[dbo].[SslCertificateServices]'))
	ALTER TABLE [dbo].[SslCertificateServices] CHECK CONSTRAINT [FK_SslCertificateServicesStatusID]
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_SslCertificateInstallServicesHostingTypeID]') AND parent_object_id = OBJECT_ID(N'[dbo].[SslCertificateInstallServices]'))
	ALTER TABLE [dbo].SslCertificateInstallServices CHECK CONSTRAINT [FK_SslCertificateInstallServicesHostingTypeID]
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_ParentServiceID' AND object_id = OBJECT_ID('Services'))
    BEGIN
        CREATE NONCLUSTERED INDEX [IX_ParentServiceID] ON [dbo].[Services] 
		(
			[ParentServiceID] ASC
		)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
    END
go

COMMIT
GO