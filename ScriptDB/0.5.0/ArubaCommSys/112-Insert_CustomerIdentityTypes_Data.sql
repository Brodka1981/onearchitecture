SET XACT_ABORT ON
BEGIN TRAN

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

/*
************* CUST_SubjectIdentityTypes *************
*/
IF NOT EXISTS(SELECT * FROM [dbo].[CUST_SubjectIdentityTypes] WHERE [IdentityTypeId] = 1)
BEGIN
	INSERT [dbo].[CUST_SubjectIdentityTypes] ([IdentityTypeId], [Description], [Notes]) VALUES (1, N'Main Data', NULL)
END
IF NOT EXISTS(SELECT * FROM [dbo].[CUST_SubjectIdentityTypes] WHERE [IdentityTypeId] = 2)
BEGIN
	INSERT [dbo].[CUST_SubjectIdentityTypes] ([IdentityTypeId], [Description], [Notes]) VALUES (2, N'Legal Representative', NULL)
END
IF NOT EXISTS(SELECT * FROM [dbo].[CUST_SubjectIdentityTypes] WHERE [IdentityTypeId] = 3)
BEGIN
	INSERT [dbo].[CUST_SubjectIdentityTypes] ([IdentityTypeId], [Description], [Notes]) VALUES (3, N'Billing Data', NULL)
END
IF NOT EXISTS(SELECT * FROM [dbo].[CUST_SubjectIdentityTypes] WHERE [IdentityTypeId] = 4)
BEGIN
	INSERT [dbo].[CUST_SubjectIdentityTypes] ([IdentityTypeId], [Description], [Notes]) VALUES (4, N'Shipping Data', NULL)
END
IF NOT EXISTS(SELECT * FROM [dbo].[CUST_SubjectIdentityTypes] WHERE [IdentityTypeId] = 5)
BEGIN
	INSERT [dbo].[CUST_SubjectIdentityTypes] ([IdentityTypeId], [Description], [Notes]) VALUES (5, N'Owner Data', NULL)
END
IF NOT EXISTS(SELECT * FROM [dbo].[CUST_SubjectIdentityTypes] WHERE [IdentityTypeId] = 6)
BEGIN
	INSERT [dbo].[CUST_SubjectIdentityTypes] ([IdentityTypeId], [Description], [Notes]) VALUES (6, N'Owner Data Legal Representative', NULL)
END

COMMIT
GO