USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'MigrationKitDeleteList')
    DROP PROCEDURE [dbo].[MigrationKitDeleteList]
GO

CREATE PROCEDURE [dbo].[MigrationKitDeleteList]
	@MigrationKitListId INT, 
	@LastModifiedByUser VARCHAR(50)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @LastModifiedDateOnUtc Datetime = GETUTCDATE();

    -- Insert statements for procedure here
	UPDATE [dbo].[MigrationKitLists] SET LastModifiedOnUtc = @LastModifiedDateOnUtc,
										 LastModifiedByUser = @LastModifiedByUser,
										 IsDeleted = 1
	WHERE MigrationKitListId = @MigrationKitListId;
	
END

GO