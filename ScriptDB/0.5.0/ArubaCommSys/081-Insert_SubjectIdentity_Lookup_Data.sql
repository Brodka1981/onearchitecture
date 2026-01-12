SET XACT_ABORT ON
BEGIN TRAN

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

set identity_insert [CUST_SubjectIdentityLegalTypes] on

IF NOT EXISTS (select * from [CUST_SubjectIdentityLegalTypes] where [SubjectIdentityLegalTypeID] = 1)
BEGIN
	INSERT [dbo].[CUST_SubjectIdentityLegalTypes] ([SubjectIdentityLegalTypeID], [Description]) VALUES (1, 'Individual')
END

IF NOT EXISTS (select * from [CUST_SubjectIdentityLegalTypes] where [SubjectIdentityLegalTypeID] = 2)
BEGIN
	INSERT [dbo].[CUST_SubjectIdentityLegalTypes] ([SubjectIdentityLegalTypeID], [Description]) VALUES (2, 'Freelance')
END

IF NOT EXISTS (select * from [CUST_SubjectIdentityLegalTypes] where [SubjectIdentityLegalTypeID] = 3)
BEGIN
	INSERT [dbo].[CUST_SubjectIdentityLegalTypes] ([SubjectIdentityLegalTypeID], [Description]) VALUES (3, 'Company_Business')
END

IF NOT EXISTS (select * from [CUST_SubjectIdentityLegalTypes] where [SubjectIdentityLegalTypeID] = 4)
BEGIN
	INSERT [dbo].[CUST_SubjectIdentityLegalTypes] ([SubjectIdentityLegalTypeID], [Description]) VALUES (4, 'IndividualBusiness')
END

set identity_insert [CUST_SubjectIdentityLegalTypes] off

COMMIT
GO
