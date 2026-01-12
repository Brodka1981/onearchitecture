USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.FiberServiceVoices') AND name = N'AssignedPhoneNumber')
BEGIN
	ALTER TABLE FiberServiceVoices ADD AssignedPhoneNumber VARCHAR(50) NULL;
END
GO
