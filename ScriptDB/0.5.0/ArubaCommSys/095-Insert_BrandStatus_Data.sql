SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaCommSys]

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

/*
************* COMM_BrandStatus *************
*/
IF NOT EXISTS (select * from [COMM_BrandStatus] where [StatusId] = 0)
BEGIN
	INSERT [dbo].[COMM_BrandStatus] ([StatusID], [Description]) VALUES (0, 'Creating')
END

IF NOT EXISTS (select * from [COMM_BrandStatus] where [StatusId] = 1)
BEGIN
	INSERT [dbo].[COMM_BrandStatus] ([StatusID], [Description]) VALUES (1, 'Active')
END

IF NOT EXISTS (select * from [COMM_BrandStatus] where [StatusId] = 2)
BEGIN
	INSERT [dbo].[COMM_BrandStatus] ([StatusID], [Description]) VALUES (2, 'Inactive')
END

IF NOT EXISTS (select * from [COMM_BrandStatus] where [StatusId] = 3)
BEGIN
	INSERT [dbo].[COMM_BrandStatus] ([StatusID], [Description]) VALUES (3, 'Activating')
END

IF NOT EXISTS (select * from [COMM_BrandStatus] where [StatusId] = 99)
BEGIN
	INSERT [dbo].[COMM_BrandStatus] ([StatusID], [Description]) VALUES (99, 'Deleted')
END

COMMIT
GO