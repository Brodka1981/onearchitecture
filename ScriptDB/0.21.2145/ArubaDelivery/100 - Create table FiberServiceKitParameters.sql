USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[FiberServiceKitParameters]') AND [type] in (N'U'))
BEGIN
    CREATE TABLE [dbo].[FiberServiceKitParameters](
        [Kit] [varchar](100) NOT NULL,
        [PrimaryNasIdentifier] [varchar](100),
        [SecondaryNasIdentifier] [varchar](100),
        [UserPort] [varchar](100),
        [ProvisioningPort] [varchar](10),
        CONSTRAINT PK_FiberServiceKitParameters PRIMARY KEY CLUSTERED (Kit ASC))
END
