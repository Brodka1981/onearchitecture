SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNextUserName')
    DROP PROCEDURE dbo.[GetNextUserName]
GO


CREATE PROCEDURE [dbo].[GetNextUserName]
	@CompanyId int,
	@UserName varchar(64) output
AS
BEGIN

	exec GetNextNumber @CompanyId, null, 'USERNAMES', @UserName output --username generators are per company
	--select @UserName

END





GO
COMMIT
GO
