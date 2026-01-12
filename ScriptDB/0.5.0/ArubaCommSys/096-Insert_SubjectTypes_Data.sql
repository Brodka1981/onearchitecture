SET XACT_ABORT ON
BEGIN TRAN

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

set identity_insert [CUST_SubjectTypes] on

IF NOT EXISTS (select * from [CUST_SubjectTypes] where [SubjectTypeID] = 1)
BEGIN
	INSERT [dbo].[CUST_SubjectTypes] ([SubjectTypeID], [Description]) VALUES (1, 'Platform')
END

IF NOT EXISTS (select * from [CUST_SubjectTypes] where [SubjectTypeID] = 2)
BEGIN
	INSERT [dbo].[CUST_SubjectTypes] ([SubjectTypeID], [Description]) VALUES (2, 'Company')
END

IF NOT EXISTS (select * from [CUST_SubjectTypes] where [SubjectTypeID] = 4)
BEGIN
	INSERT [dbo].[CUST_SubjectTypes] ([SubjectTypeID], [Description]) VALUES (4, 'Customer')
END

set identity_insert [CUST_SubjectTypes] off

COMMIT
GO