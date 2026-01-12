SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO


IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Office365Services_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[Office365Services]'))
	ALTER TABLE [dbo].[Office365Services]  WITH CHECK ADD  CONSTRAINT [FK_Office365Services_Services] FOREIGN KEY([ServiceID]) REFERENCES [dbo].[Services] ([ServiceID])
GO
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Office365Services_Services]') AND parent_object_id = OBJECT_ID(N'[dbo].[Office365Services]'))
	ALTER TABLE [dbo].[Office365Services] CHECK CONSTRAINT [FK_Office365Services_Services]
GO




IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClassOfServiceMappings_ClassesOfService]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClassOfServiceMappings]'))
	ALTER TABLE [dbo].[ClassOfServiceMappings]  WITH CHECK ADD  CONSTRAINT [FK_ClassOfServiceMappings_ClassesOfService] FOREIGN KEY([ClassOfServiceId]) REFERENCES [dbo].[ClassesOfService] ([ClassOfServiceID])
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ServiceItem_Service]') AND parent_object_id = OBJECT_ID(N'[dbo].[ServiceItem]'))
	ALTER TABLE [dbo].[ServiceItem]  WITH CHECK ADD  CONSTRAINT [FK_ServiceItem_Service] FOREIGN KEY([ServiceID])
	REFERENCES [dbo].[Services] ([ServiceID])
GO


COMMIT
GO