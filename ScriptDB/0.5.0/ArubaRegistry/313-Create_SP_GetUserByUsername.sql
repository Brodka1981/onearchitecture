SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetUserByUsername')
    DROP PROCEDURE dbo.[GetUserByUsername]
GO

CREATE PROCEDURE [dbo].[GetUserByUsername]
	@Username VARCHAR(50),
	@CompanyID int
AS
Begin
	
    IF @Username IS NOT NULL 
    BEGIN
	
		SELECT UserId, Username, CompanyId, StatusId, SubjectId
		FROM Users	   
		WHERE Username = @Username 
		AND CompanyId = @CompanyID
     
     END
END


GO
COMMIT
GO
