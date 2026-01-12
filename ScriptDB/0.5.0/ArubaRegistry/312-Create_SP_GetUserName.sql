SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetUserName')
    DROP PROCEDURE dbo.[GetUserName]
GO

CREATE PROCEDURE [dbo].[GetUserName]
	-- Add the parameters for the stored procedure here
	@StartChar char,
	@CompanyId int,
	@UserName nvarchar(50) output
AS
BEGIN

	DECLARE @maxIndex  int
	
	IF  (SELECT COUNT(*) FROM [dbo].[Users] WHERE [Username] = @StartChar + '00000') > 0
		SET @maxIndex = (SELECT MAX(CAST(SUBSTRING([Username],2,5) AS int)) + 1
			FROM [dbo].[Users]
			WITH (TABLOCKX)
			WHERE [CompanyId] = @CompanyId and SUBSTRING([Username],1,1) = @StartChar)

	ELSE
		SET @maxIndex = 0
		
	SET @UserName = (@StartChar + REPLACE(STR(CAST(@maxIndex as varchar(5)), 5), SPACE(1), '0'))
		
	SELECT @UserName

END


GO
COMMIT
GO
