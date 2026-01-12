SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetUserByUserId')
    DROP PROCEDURE dbo.[GetUserByUserId]
GO

CREATE procedure [dbo].[GetUserByUserId]
	@UserId int
as
Begin
	
	IF @UserId is not null 
	BEGIN
	
		select UserId, Username, CompanyId, StatusId
		  from Users	   
		 where UserId = @UserId 
			   
	 
	 END
end


GO
COMMIT
GO
