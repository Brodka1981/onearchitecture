SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GenerateUsernameRemindRequest')
    DROP PROCEDURE dbo.[GenerateUsernameRemindRequest]
GO

CREATE PROCEDURE [dbo].[GenerateUsernameRemindRequest]
	@RequestToken uniqueidentifier,
	@SearchType nchar(50),
	@SearchValue nchar(255),
	@CreatedBy varchar(64)
AS
BEGIN
	
	INSERT INTO [dbo].[UsernameRemindRequest]
	(
		RequestToken, 
		SearchType, 
		SearchValue,
		IsProcessed,
		CreatedOnUtc,
		CreatedBy
	)
	VALUES
	(
		@RequestToken,
		@SearchType, 
		@SearchValue,
		0,
		GETUTCDATE(),
		@CreatedBy
	)

END


GO
COMMIT
GO
