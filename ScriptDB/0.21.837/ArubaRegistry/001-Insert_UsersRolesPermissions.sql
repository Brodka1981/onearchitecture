SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE [ArubaRegistry]
GO

DECLARE @UserName_DocFlyGateway VARCHAR(50) = 'proxyapi-docfly@aruba.it'

DECLARE @RoleName_DocFlyNoticeSender VARCHAR(64) = 'DocflyNoticeSender'

DECLARE @PermissionDescription_DocFlyNoticeSending VARCHAR(64) = 'DocFlyNoticeSending'

-------------------------------------------------------------------------------------
--------------------------- Insert Users --------------------------------------------
-------------------------------------------------------------------------------------

DECLARE @Operator VARCHAR(64) = 'system'
DECLARE @CurrentDate DATETIME = GETDATE()

DECLARE @UserID_DocFlyGateway INT

EXEC [AddUser]	@UserName_DocFlyGateway,	1,	1,	1,	@CurrentDate,	@Operator,	@CurrentDate,	@Operator,	0,	@UserID_DocFlyGateway OUTPUT
EXEC [ArubaCommSys].[dbo].[AddUser]	@UserID_DocFlyGateway,		@UserName_DocFlyGateway,	1,	1,	1,	@CurrentDate,	@Operator,	@CurrentDate,	@Operator,	0

-------------------------------------------------------------------------------------
--------------------------- Insert Roles --------------------------------------------
-------------------------------------------------------------------------------------

DECLARE @RoleID_DocFlyNoticeSender INT

EXEC [AddRole]	@RoleName_DocFlyNoticeSender,	0,	@RoleID_DocFlyNoticeSender OUTPUT

-------------------------------------------------------------------------------------
------------------------- Insert Users Roles ----------------------------------------
-------------------------------------------------------------------------------------

EXEC [AddUserRole]	@UserName_DocFlyGateway,	@RoleName_DocFlyNoticeSender


-------------------------------------------------------------------------------------
----------------------- Insert Permissions ------------------------------------------
-------------------------------------------------------------------------------------

EXEC [AddRolePermission]	@PermissionDescription_DocFlyNoticeSending,     @RoleID_DocFlyNoticeSender

COMMIT