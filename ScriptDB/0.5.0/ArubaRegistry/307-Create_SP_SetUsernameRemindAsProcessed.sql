SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SetUsernameRemindAsProcessed')
    DROP PROCEDURE dbo.[SetUsernameRemindAsProcessed]
GO

CREATE PROCEDURE [dbo].[SetUsernameRemindAsProcessed]
	@RequestToken varchar(64),
	@ModifiedBy varchar(64)
AS
BEGIN
	
	UPDATE UsernameRemindRequest
	   SET IsProcessed = 1,		   
		   ModifyOnUtc = GETUTCDATE(),
		   ModifiedBy  = @ModifiedBy
     WHERE RequestToken = @RequestToken
	
END


GO
COMMIT
GO
