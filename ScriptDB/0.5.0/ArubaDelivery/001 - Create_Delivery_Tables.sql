SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ParameterTypes]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[ParameterTypes](
		[ParameterTypeID] [int] NOT NULL,
		[Name] [nvarchar](50) NOT NULL,
	 CONSTRAINT [PK_COMM_ParameterTypes] PRIMARY KEY CLUSTERED 
	(
		[ParameterTypeID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
END
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UoM]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[UoM](
		[UoMID] [varchar](50) NOT NULL,
		[Abbrevation] [nvarchar](50) NULL,
		[EnglishName] [nvarchar](50) NULL,
	 CONSTRAINT [PK_COMM_UoM] PRIMARY KEY CLUSTERED 
	(
		[UoMID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
END
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ProvisioningTypes]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[ProvisioningTypes](
		[ProvisioningTypeID] [int] NOT NULL,
		[Description] [nvarchar](50) NOT NULL,
	 CONSTRAINT [PK_COMM_ProvisioningTypes] PRIMARY KEY CLUSTERED 
	(
		[ProvisioningTypeID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
END
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ProvisioningParameters]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[ProvisioningParameters](
		[PrevisioningTypeID] [int] NOT NULL,
		[ParameterName] [nvarchar](50) NOT NULL,
		[ParameterTypeID] [int] NOT NULL,
		[IsUserSpecified] [bit] NOT NULL,
		[UoMID] [varchar](50) NOT NULL,
		[IsDescriptive] [bit] NOT NULL,
		[CopyEverywhere] [bit] NOT NULL,
		[IsMandatory] [bit] NOT NULL,
	 CONSTRAINT [PK_COMM_ProvisioningParameters] PRIMARY KEY CLUSTERED 
	(
		[PrevisioningTypeID] ASC,
		[ParameterName] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[ProvisioningParameters] ADD  DEFAULT ((0)) FOR [IsDescriptive]

	ALTER TABLE [dbo].[ProvisioningParameters] ADD  CONSTRAINT [DF_ProvisioningParameters_CopyEverywhere]  DEFAULT ((0)) FOR [CopyEverywhere]

END
GO
COMMIT
GO