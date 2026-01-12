SET XACT_ABORT ON
BEGIN TRAN

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (select * from [CUST_CompatibilityLevels] where [CompatibilityLevelId] = 0)
BEGIN
	INSERT [dbo].[CUST_CompatibilityLevels] ([CompatibilityLevelId], [Description]) VALUES (0, 'Undefined')
END

IF NOT EXISTS (select * from [CUST_CompatibilityLevels] where [CompatibilityLevelId] = 1)
BEGIN
	INSERT [dbo].[CUST_CompatibilityLevels] ([CompatibilityLevelId], [Description]) VALUES (1, 'New Architecture')
END

IF NOT EXISTS (select * from [CUST_CompatibilityLevels] where [CompatibilityLevelId] = 2)
BEGIN
	INSERT [dbo].[CUST_CompatibilityLevels] ([CompatibilityLevelId], [Description]) VALUES (2, 'Old Architecture')
END

COMMIT
GO
