SET XACT_ABORT ON
BEGIN TRAN

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

/*
************* UserStatus *************
*/
IF NOT EXISTS (select * from [UserStatus] where [StatusId] = 0)
BEGIN
	INSERT [dbo].[UserStatus] ([StatusID], [Description]) VALUES (0, 'Creating')
END

IF NOT EXISTS (select * from [UserStatus] where [StatusId] = 1)
BEGIN
	INSERT [dbo].[UserStatus] ([StatusID], [Description]) VALUES (1, 'Active')
END

IF NOT EXISTS (select * from [UserStatus] where [StatusId] = 2)
BEGIN
	INSERT [dbo].[UserStatus] ([StatusID], [Description]) VALUES (2, 'Inactive')
END

IF NOT EXISTS (select * from [UserStatus] where [StatusId] = 3)
BEGIN
	INSERT [dbo].[UserStatus] ([StatusID], [Description]) VALUES (3, 'Activating')
END

IF NOT EXISTS (select * from [UserStatus] where [StatusId] = 4)
BEGIN
	INSERT [dbo].[UserStatus] ([StatusID], [Description]) VALUES (4, 'Importing')
END

IF NOT EXISTS (select * from [UserStatus] where [StatusId] = 99)
BEGIN
	INSERT [dbo].[UserStatus] ([StatusID], [Description]) VALUES (99, 'Deleted')
END

COMMIT
GO