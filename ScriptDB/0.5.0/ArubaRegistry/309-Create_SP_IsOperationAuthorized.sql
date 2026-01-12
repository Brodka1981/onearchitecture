SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'IsOperationAuthorized')
    DROP PROCEDURE dbo.[IsOperationAuthorized]
GO

CREATE PROCEDURE [dbo].[IsOperationAuthorized]
	@ServiceName VARCHAR(64),
	@OperationName VARCHAR(64),
	@RoleID INT
AS
BEGIN

SELECT CAST(
   CASE WHEN EXISTS(
       SELECT * 
       FROM [dbo].[OperationPermissions] AS perm 
       INNER JOIN [dbo].[Operations] AS operations ON perm.OperationID = operations.OperationID
	   inner join RolePermissions RP on rp.PermissionID = perm.PermissionID
	          
	   WHERE [RoleID] = @RoleID 	  
	   AND operations.ServiceName =  @ServiceName
	   AND operations.OperationName = @OperationName
   )
       THEN 1 
   ELSE 0 
   END 
AS BIT)

END


GO
COMMIT
GO
