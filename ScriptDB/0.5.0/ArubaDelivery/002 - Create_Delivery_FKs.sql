SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProvisioningParameters_ParameterTypes]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProvisioningParameters]'))
	ALTER TABLE [dbo].[ProvisioningParameters]  WITH CHECK ADD  CONSTRAINT [FK_ProvisioningParameters_ParameterTypes] FOREIGN KEY([ParameterTypeID])
	REFERENCES [dbo].[ParameterTypes] ([ParameterTypeID])
GO
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProvisioningParameters_ParameterTypes]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProvisioningParameters]'))
	ALTER TABLE [dbo].[ProvisioningParameters] CHECK CONSTRAINT [FK_ProvisioningParameters_ParameterTypes]
GO
/****** Object:  ForeignKey [FK_ProvisioningParameters_UoM]    Script Date: 08/20/2014 17:43:02 ******/
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProvisioningParameters_UoM]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProvisioningParameters]'))
	ALTER TABLE [dbo].[ProvisioningParameters]  WITH CHECK ADD  CONSTRAINT [FK_ProvisioningParameters_UoM] FOREIGN KEY([UoMID])
	REFERENCES [dbo].[UoM] ([UoMID])
GO
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProvisioningParameters_UoM]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProvisioningParameters]'))
	ALTER TABLE [dbo].[ProvisioningParameters] CHECK CONSTRAINT [FK_ProvisioningParameters_UoM]
GO

COMMIT
GO