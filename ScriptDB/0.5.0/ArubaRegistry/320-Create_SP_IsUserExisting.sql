SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'IsUserExisting')
    DROP PROCEDURE dbo.[IsUserExisting]
GO
CREATE PROCEDURE [dbo].[IsUserExisting]
	@Username NVARCHAR(50),
	@CompanyID INT	
AS
BEGIN

SELECT CAST(
   CASE WHEN EXISTS(
       SELECT * 
       FROM [dbo].[Users]              
	   WHERE [Username] = @Username 	  
	   AND [CompanyId] =  @CompanyID
	   AND [StatusId] <> 4
   )
       THEN 1 
   ELSE 0 
   END 
AS BIT)

END

GO
COMMIT
GO
