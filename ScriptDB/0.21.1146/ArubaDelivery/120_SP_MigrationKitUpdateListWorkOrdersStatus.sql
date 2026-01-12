USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'MigrationKitUpdateListWorkOrdersStatus')
    DROP PROCEDURE [dbo].[MigrationKitUpdateListWorkOrdersStatus]
GO

CREATE PROCEDURE [dbo].[MigrationKitUpdateListWorkOrdersStatus]
	@MigrationKitListId INT, 
	@WorkOrdersCreationStatusId INT,
	@LastModifiedByUser VARCHAR(50)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @LastModifiedDateOnUtc Datetime = GETUTCDATE();

    -- Insert statements for procedure here
	UPDATE [dbo].[MigrationKitLists] SET LastModifiedOnUtc = @LastModifiedDateOnUtc,
										 WorkOrdersCreationStatusId = @WorkOrdersCreationStatusId,
										 LastModifiedByUser = @LastModifiedByUser
	WHERE MigrationKitListId = @MigrationKitListId;
	
END

GO