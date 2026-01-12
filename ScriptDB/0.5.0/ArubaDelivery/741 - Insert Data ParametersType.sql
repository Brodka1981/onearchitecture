SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

	IF NOT EXISTS (SELECT * FROM [dbo].[ParameterTypes] WHERE [ParameterTypeID] = 1)
		INSERT [dbo].[ParameterTypes] ([ParameterTypeID], [Name]) VALUES (1, N'domain-name')
	IF NOT EXISTS (SELECT * FROM [dbo].[ParameterTypes] WHERE [ParameterTypeID] = 2)	
		INSERT [dbo].[ParameterTypes] ([ParameterTypeID], [Name]) VALUES (2, N'ascii-string')
	IF NOT EXISTS (SELECT * FROM [dbo].[ParameterTypes] WHERE [ParameterTypeID] = 3)	
		INSERT [dbo].[ParameterTypes] ([ParameterTypeID], [Name]) VALUES (3, N'integer')
	IF NOT EXISTS (SELECT * FROM [dbo].[ParameterTypes] WHERE [ParameterTypeID] = 4)	
		INSERT [dbo].[ParameterTypes] ([ParameterTypeID], [Name]) VALUES (4, N'host')
	IF NOT EXISTS (SELECT * FROM [dbo].[ParameterTypes] WHERE [ParameterTypeID] = 5)
		INSERT [dbo].[ParameterTypes] ([ParameterTypeID], [Name]) VALUES (5, N'host-list')
	IF NOT EXISTS (SELECT * FROM [dbo].[ParameterTypes] WHERE [ParameterTypeID] = 6)
		INSERT [dbo].[ParameterTypes] ([ParameterTypeID], [Name]) VALUES (6, N'url')
	IF NOT EXISTS (SELECT * FROM [dbo].[ParameterTypes] WHERE [ParameterTypeID] = 7)
		INSERT [dbo].[ParameterTypes] ([ParameterTypeID], [Name]) VALUES (7, N'mailbox-name')

COMMIT
GO