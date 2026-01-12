USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.FiberServices') AND name = N'ActivationIstatCode')
BEGIN
	ALTER TABLE FiberServices ADD ActivationIstatCode VARCHAR(10) NULL;
END
GO
