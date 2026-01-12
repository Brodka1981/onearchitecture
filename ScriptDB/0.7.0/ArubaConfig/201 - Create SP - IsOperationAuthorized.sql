USE [ArubaConfig]
GO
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
       FROM [dbo].[OperationAuthorizations_OLD] AS auth 
       INNER JOIN [dbo].[Operations_OLD] AS operations ON auth.OperationID = operations.OperationID
       WHERE [RoleID] = @RoleID AND [IsAllowed] = 1 AND @ServiceName = operations.ServiceName AND @OperationName = operations.OperationName
   )
       THEN 1 
   ELSE 0 
   END 
AS BIT)

END

GO
COMMIT
GO
