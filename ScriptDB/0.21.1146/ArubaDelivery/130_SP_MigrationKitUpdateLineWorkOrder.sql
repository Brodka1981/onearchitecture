USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'MigrationKitUpdateLineWorkOrder')
    DROP PROCEDURE [dbo].[MigrationKitUpdateLineWorkOrder]
GO

CREATE PROCEDURE [dbo].[MigrationKitUpdateLineWorkOrder]
	@MigrationKitLineId INT,
	@WorkOrderId INT, 
	@LastModifiedByUser VARCHAR(50)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @LastModifiedDateOnUtc Datetime = GETUTCDATE();

	UPDATE [dbo].[MigrationKitLines] SET WorkOrderId = @WorkOrderId,
										 LastModifiedByUser = @LastModifiedByUser,
										 LastModifiedOnUtc = @LastModifiedDateOnUtc
	WHERE MigrationKitLineId = @MigrationKitLineId;
END

GO