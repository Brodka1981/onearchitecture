USE [ArubaConfig]
GO
/****** Object:  Table [dbo].[ErrorCodeFamilies]    Script Date: 10/27/2014 11:47:12 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ErrorCodeFamilies]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[ErrorCodeFamilies](
	[ErrorCodeFamilyID] [int] NOT NULL,
 CONSTRAINT [PK_ErrorCodeFamilies] PRIMARY KEY CLUSTERED 
(
	[ErrorCodeFamilyID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
END
GO
/****** Object:  Table [dbo].[SSODestinationServices]    Script Date: 10/27/2014 11:47:12 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SSODestinationServices]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[SSODestinationServices](
	[ServiceName] [varchar](255) NOT NULL,
	[CompanyID] [int] NULL,
	[CompanyCode] [varchar](50) NULL,
	[BrandID] [int] NULL,
	[BrandCode] [varchar](50) NULL,
	[DestinationHttpMethod] [varchar](255) NULL,
	[DestinationUrl] [varchar](255) NOT NULL,
	[RequiredBrandCodes] [varchar](255) NULL,
	[RequiredSubjectTypes] [varchar](255) NULL,
	[RequiredRoles] [varchar](255) NULL
) ON [PRIMARY]
END
GO
SET ANSI_PADDING OFF
GO
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[SSODestinationServices]') AND name = N'IX_SSODestinationServices')
CREATE UNIQUE NONCLUSTERED INDEX [IX_SSODestinationServices] ON [dbo].[SSODestinationServices] 
(
	[ServiceName] ASC,
	[CompanyID] ASC,
	[BrandID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Operations_OLD]    Script Date: 10/27/2014 11:47:12 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Operations_OLD]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[Operations_OLD](
	[OperationID] [int] IDENTITY(1,1) NOT NULL,
	[ServiceName] [varchar](64) NOT NULL,
	[OperationName] [varchar](64) NOT NULL,
 CONSTRAINT [PK_Operations] PRIMARY KEY CLUSTERED 
(
	[OperationID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
END
GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[OperationAuthorizations_OLD]    Script Date: 10/27/2014 11:47:12 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[OperationAuthorizations_OLD]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[OperationAuthorizations_OLD](
	[OperationAuthorizationID] [int] IDENTITY(1,1) NOT NULL,
	[OperationID] [int] NOT NULL,
	[RoleID] [int] NOT NULL,
	[IsAllowed] [bit] NOT NULL,
 CONSTRAINT [PK_OperationAuthorizations] PRIMARY KEY CLUSTERED 
(
	[OperationAuthorizationID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
END
GO
/****** Object:  Table [dbo].[ErrorCodes]    Script Date: 10/27/2014 11:47:12 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ErrorCodes]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[ErrorCodes](
	[ErrorCodeID] [int] IDENTITY(1,1) NOT NULL,
	[ErrorCodeFamilyID] [int] NOT NULL,
	[ErrorCode] [varchar](16) NOT NULL,
	[Description] [varchar](64) NOT NULL,
 CONSTRAINT [PK_ErrorCode] PRIMARY KEY CLUSTERED 
(
	[ErrorCodeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
END
GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[ValidationRules]    Script Date: 10/27/2014 11:47:12 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ValidationRules]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[ValidationRules](
	[ValidationRuleID] [int] IDENTITY(1,1) NOT NULL,
	[EntityName] [varchar](128) NOT NULL,
	[PropertyName] [varchar](64) NOT NULL,
	[CompanyID] [int] NULL,
	[ProductFamilyID] [int] NULL,
	[ProductID] [int] NULL,
	[IsMandatory] [bit] NOT NULL,
	[ValidationRegex] [varchar](2048) NULL,
	[ErrorCodeID] [int] NOT NULL,
	[MinValue] [decimal](28, 8) NULL,
	[MaxValue] [decimal](28, 8) NULL,
	[ReferencePropertyValidationRuleID] [int] NULL,
	[Description] [varchar](255) NULL,
	[CustomValidationKey] [varchar](500) NULL,
	[IsReadonly] [bit] NOT NULL,
 CONSTRAINT [PK_ValidationRules] PRIMARY KEY CLUSTERED 
(
	[ValidationRuleID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
END
GO
SET ANSI_PADDING OFF
GO
/****** Object:  Default [DF_ValidationRules_Readonly]    Script Date: 10/27/2014 11:47:12 ******/
IF Not EXISTS (SELECT * FROM sys.default_constraints WHERE object_id = OBJECT_ID(N'[dbo].[DF_ValidationRules_Readonly]') AND parent_object_id = OBJECT_ID(N'[dbo].[ValidationRules]'))
Begin
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_ValidationRules_Readonly]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[ValidationRules] ADD  CONSTRAINT [DF_ValidationRules_Readonly]  DEFAULT ((0)) FOR [IsReadonly]
END


End
GO
/****** Object:  ForeignKey [FK_ErrorCodes_ErrorCodeFamilies]    Script Date: 10/27/2014 11:47:12 ******/
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ErrorCodes_ErrorCodeFamilies]') AND parent_object_id = OBJECT_ID(N'[dbo].[ErrorCodes]'))
ALTER TABLE [dbo].[ErrorCodes]  WITH CHECK ADD  CONSTRAINT [FK_ErrorCodes_ErrorCodeFamilies] FOREIGN KEY([ErrorCodeFamilyID])
REFERENCES [dbo].[ErrorCodeFamilies] ([ErrorCodeFamilyID])
GO
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ErrorCodes_ErrorCodeFamilies]') AND parent_object_id = OBJECT_ID(N'[dbo].[ErrorCodes]'))
ALTER TABLE [dbo].[ErrorCodes] CHECK CONSTRAINT [FK_ErrorCodes_ErrorCodeFamilies]
GO
/****** Object:  ForeignKey [FK_OperationAuthorizations_Operations]    Script Date: 10/27/2014 11:47:12 ******/
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_OperationAuthorizations_Operations]') AND parent_object_id = OBJECT_ID(N'[dbo].[OperationAuthorizations_OLD]'))
ALTER TABLE [dbo].[OperationAuthorizations_OLD]  WITH CHECK ADD  CONSTRAINT [FK_OperationAuthorizations_Operations] FOREIGN KEY([OperationID])
REFERENCES [dbo].[Operations_OLD] ([OperationID])
GO
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_OperationAuthorizations_Operations]') AND parent_object_id = OBJECT_ID(N'[dbo].[OperationAuthorizations_OLD]'))
ALTER TABLE [dbo].[OperationAuthorizations_OLD] CHECK CONSTRAINT [FK_OperationAuthorizations_Operations]
GO
/****** Object:  ForeignKey [FK_ValidationRules_ErrorCodes]    Script Date: 10/27/2014 11:47:12 ******/
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ValidationRules_ErrorCodes]') AND parent_object_id = OBJECT_ID(N'[dbo].[ValidationRules]'))
ALTER TABLE [dbo].[ValidationRules]  WITH CHECK ADD  CONSTRAINT [FK_ValidationRules_ErrorCodes] FOREIGN KEY([ErrorCodeID])
REFERENCES [dbo].[ErrorCodes] ([ErrorCodeID])
GO
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ValidationRules_ErrorCodes]') AND parent_object_id = OBJECT_ID(N'[dbo].[ValidationRules]'))
ALTER TABLE [dbo].[ValidationRules] CHECK CONSTRAINT [FK_ValidationRules_ErrorCodes]
GO
/****** Object:  ForeignKey [FK_ValidationRules_ValidationRules]    Script Date: 10/27/2014 11:47:12 ******/
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ValidationRules_ValidationRules]') AND parent_object_id = OBJECT_ID(N'[dbo].[ValidationRules]'))
ALTER TABLE [dbo].[ValidationRules]  WITH CHECK ADD  CONSTRAINT [FK_ValidationRules_ValidationRules] FOREIGN KEY([ReferencePropertyValidationRuleID])
REFERENCES [dbo].[ValidationRules] ([ValidationRuleID])
GO
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ValidationRules_ValidationRules]') AND parent_object_id = OBJECT_ID(N'[dbo].[ValidationRules]'))
ALTER TABLE [dbo].[ValidationRules] CHECK CONSTRAINT [FK_ValidationRules_ValidationRules]
GO
