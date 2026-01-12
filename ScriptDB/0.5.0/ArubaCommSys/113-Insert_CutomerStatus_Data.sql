SET XACT_ABORT ON
BEGIN TRAN

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

/*
************* CUST_SubjectsStatus *************
*/
IF NOT EXISTS (select * from [CUST_SubjectsStatus] where [StatusId] = 0)
BEGIN
	INSERT [dbo].[CUST_SubjectsStatus] ([StatusID], [Description]) VALUES (0, 'Creating')
END

IF NOT EXISTS (select * from [CUST_SubjectsStatus] where [StatusId] = 1)
BEGIN
	INSERT [dbo].[CUST_SubjectsStatus] ([StatusID], [Description]) VALUES (1, 'Active')
END

IF NOT EXISTS (select * from [CUST_SubjectsStatus] where [StatusId] = 2)
BEGIN
	INSERT [dbo].[CUST_SubjectsStatus] ([StatusID], [Description]) VALUES (2, 'Inactive')
END

IF NOT EXISTS (select * from [CUST_SubjectsStatus] where [StatusId] = 3)
BEGIN
	INSERT [dbo].[CUST_SubjectsStatus] ([StatusID], [Description]) VALUES (3, 'Activating')
END

IF NOT EXISTS (select * from [CUST_SubjectsStatus] where [StatusId] = 99)
BEGIN
	INSERT [dbo].[CUST_SubjectsStatus] ([StatusID], [Description]) VALUES (99, 'Deleted')
END

COMMIT
GO