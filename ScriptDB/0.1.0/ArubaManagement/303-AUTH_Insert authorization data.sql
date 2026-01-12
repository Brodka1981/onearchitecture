SET XACT_ABORT ON
BEGIN TRAN
GO

-- Roles
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Roles] WHERE [RoleID] = 1)
BEGIN
	INSERT INTO [dbo].[AUTH_Roles] ([RoleID], [Description]) VALUES (1, N'Anonymous')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Roles] WHERE [RoleID] = 2)
BEGIN
	INSERT INTO [dbo].[AUTH_Roles] ([RoleID], [Description]) VALUES (2, N'Customer')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Roles] WHERE [RoleID] = 3)
BEGIN
	INSERT INTO [dbo].[AUTH_Roles] ([RoleID], [Description]) VALUES (3, N'CompanyAdmin')
END

SET IDENTITY_INSERT [dbo].[AUTH_Operations] ON 
-- Operations
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 1)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (1, N'Geography', N'GetCountries')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 2)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (2, N'Contract', N'Get')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 3)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (3, N'Contract', N'GetContractsByFlow')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 4)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (4, N'Contract', N'GetContractsByProduct')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 5)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (5, N'Contract', N'PutContractSignature')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 6)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (6, N'Contract', N'PostContractSignature')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 7)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (7, N'Company', N'Get')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 8)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (8, N'Company', N'Post')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 9)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (9, N'Company', N'PostCustom')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 10)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (10, N'System', N'ReloadConfigCache')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 11)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (11, N'System', N'ReloadValidationCache')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 12)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (12, N'Customer', N'Get')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 13)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (13, N'Customer', N'GetCustomerByLogin')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 14)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (14, N'Customer', N'PostCustomer')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 15)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (15, N'Customer', N'PutCustomer')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 16)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (16, N'Authentication', N'PostPasswordResetRequest')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 17)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (17, N'Authentication', N'PostChangePasswordRequest')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 18)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (18, N'Notifications', N'Get')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 19)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (19, N'Notifications', N'PutReadNotificationEvent')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 20)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (20, N'Order', N'GetPaymentTypes')
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Operations] WHERE [OperationID] = 21)
BEGIN
	INSERT [dbo].[AUTH_Operations] ([OperationID], [ServiceName], [OperationName]) VALUES (21, N'Order', N'PostOrderDedicatedServers')
END
-- retsart from ID 27

SET IDENTITY_INSERT [dbo].[AUTH_Operations] OFF
GO

SET IDENTITY_INSERT [dbo].[AUTH_OperationAuthorizations] ON 
-- Operation Authorizations
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 3)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (3, 1, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 4)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (4, 2, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 5)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (5, 3, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 6)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (6, 4, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 7)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (7, 5, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 8)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (8, 6, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 9)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (9, 7, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 10)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (10, 8, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 11)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (11, 9, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 12)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (12, 10, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 13)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (13, 11, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 14)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (14, 12, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 15)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (15, 13, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 16)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (16, 14, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 17)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (17, 15, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 18)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (18, 1, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 19)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (19, 2, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 20)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (20, 3, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 21)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (21, 4, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 22)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (22, 5, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 23)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (23, 6, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 24)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (24, 7, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 25)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (25, 8, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 26)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (26, 9, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 27)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (27, 10, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 28)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (28, 11, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 29)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (29, 12, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 30)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (30, 13, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 31)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (31, 14, 2, 0)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 32)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (32, 15, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 33)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (33, 16, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 34)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (34, 16, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 35)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (35, 17, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 36)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (36, 17, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 37)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (37, 18, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 38)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (38, 18, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 39)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (39, 19, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 40)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (40, 19, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 41)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (41, 20, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 42)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (42, 20, 3, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 43)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (43, 21, 2, 1)
END
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_OperationAuthorizations] WHERE [OperationAuthorizationID] = 44)
BEGIN
	INSERT [dbo].[AUTH_OperationAuthorizations] ([OperationAuthorizationID], [OperationID], [RoleID], [IsAllowed]) VALUES (44, 21, 3, 1)
END
-- restart from ID 55

SET IDENTITY_INSERT [dbo].[AUTH_OperationAuthorizations] OFF
GO

SET IDENTITY_INSERT [dbo].[AUTH_UserRoles] ON 
-- UserRoles
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_UserRoles] WHERE [UserRoleID] = 1)
BEGIN
	INSERT [dbo].[AUTH_UserRoles] ([UserRoleID], [Username], [RoleID]) VALUES (1, N'WebApiTest', 2)
END

SET IDENTITY_INSERT [dbo].[AUTH_UserRoles] OFF
GO

COMMIT
GO