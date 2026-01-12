USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'MigrationKitInsertList')
    DROP PROCEDURE [dbo].[MigrationKitInsertList]
GO

CREATE PROCEDURE [dbo].[MigrationKitInsertList]
	@Name VARCHAR(100),
	@FiberServiceProviderId INT, 
	@Description VARCHAR(100),
	@SourceFileName VARCHAR(100),
	@CreatedByUser VARCHAR(50)
AS
BEGIN
	DECLARE @MigrationKitListId int;
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @CreationDateOnUtc Datetime = GETUTCDATE();

    -- Insert statements for procedure here
	INSERT INTO MigrationKitLists([Name],[FiberServiceProviderId],[Description],[WorkOrdersCreationStatusId],[SourceFileName],[CreatedOnUtc],[CreatedByUser])
	VALUES (@Name, @FiberServiceProviderId, @Description, 0, @SourceFileName, @CreationDateOnUtc, @CreatedByUser)
	
	SET @MigrationKitListId = SCOPE_IDENTITY();

	SELECT @MigrationKitListId AS MigrationKitListId
END

GO