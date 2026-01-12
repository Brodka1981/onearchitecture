SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'IsDescriptive' AND Object_ID = Object_ID(N'ProvisioningParameters'))
BEGIN
	ALTER TABLE [dbo].[ProvisioningParameters] ADD [IsDescriptive] [bit] NOT NULL DEFAULT(0)
END

COMMIT