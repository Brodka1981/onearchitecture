SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'LoadUserNameRequestParameter')
    DROP PROCEDURE dbo.[LoadUserNameRequestParameter]
GO

CREATE PROCEDURE [dbo].[LoadUserNameRequestParameter]
	@RequestToken varchar(64)
AS
BEGIN
	SELECT SearchType, SearchValue
	FROM [dbo].[UsernameRemindRequest]
	WHERE RequestToken = @RequestToken
END


GO
COMMIT
GO
