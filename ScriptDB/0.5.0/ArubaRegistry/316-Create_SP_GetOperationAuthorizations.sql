SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOperationAuthorizations')
    DROP PROCEDURE dbo.[GetOperationAuthorizations]
GO

CREATE PROCEDURE [dbo].[GetOperationAuthorizations]
	@UserId int
AS
BEGIN
	SELECT		o.OperationName,
				o.ServiceName,
				CAST(CASE WHEN EXISTS(SELECT * FROM Operations ops 
					INNER JOIN	OperationPermissions op ON op.OperationID = ops.OperationID
					INNER JOIN	Permissions p ON p.PermissionID = op.PermissionID
					INNER JOIN	RolePermissions rp ON rp.PermissionID = p.PermissionID
					INNER JOIN	Roles r ON r.RoleID = rp.RoleID
					INNER JOIN	UserRoles ur ON ur.RoleID = r.RoleID
					INNER JOIN	Users u ON u.UserId = ur.UserId
					where		u.UserId = @UserId and o.OperationName = ops.OperationName and o.ServiceName = ops.ServiceName) 
						THEN 1 
					ELSE 
						0 
					END 
				AS BIT) as "IsAllowed"
	FROM		Operations o		
	GROUP BY	OperationName, ServiceName
END

GO
COMMIT
GO
