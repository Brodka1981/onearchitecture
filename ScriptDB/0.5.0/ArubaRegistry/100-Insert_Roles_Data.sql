SET XACT_ABORT ON
BEGIN TRAN
GO

set identity_insert [dbo].[Roles] on

IF NOT EXISTS(SELECT * FROM [dbo].[Roles] WHERE [RoleID] = 1)
BEGIN
	INSERT INTO [dbo].[Roles] ([RoleID], [Description]) VALUES (1, N'Anonymous')
END

IF NOT EXISTS(SELECT * FROM [dbo].[Roles] WHERE [RoleID] = 2)
BEGIN
	INSERT INTO [dbo].[Roles] ([RoleID], [Description]) VALUES (2, N'Customer')
END

IF NOT EXISTS(SELECT * FROM [dbo].[Roles] WHERE [RoleID] = 3)
BEGIN
	INSERT INTO [dbo].[Roles] ([RoleID], [Description]) VALUES (3, N'CompanyAdmin')
END

IF NOT EXISTS(SELECT * FROM [dbo].[Roles] WHERE [RoleID] = 4)
BEGIN
	INSERT INTO [dbo].[Roles] ([RoleID], [Description]) VALUES (4, N'Operator')
END
GO

set identity_insert [dbo].[Roles] off

COMMIT
GO
