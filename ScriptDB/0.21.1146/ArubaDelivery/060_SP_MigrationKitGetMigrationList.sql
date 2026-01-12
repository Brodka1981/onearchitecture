USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'MigrationKitGetMigrationList')
    DROP PROCEDURE [dbo].[MigrationKitGetMigrationList]
GO

CREATE PROCEDURE [dbo].[MigrationKitGetMigrationList]
	@ListId INT 
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
		MKL.MigrationKitListId, MKL.Name, MKL.FiberServiceProviderId, MKL.Description,
		MKL.WorkOrdersCreationStatusId, MKL.SourceFileName, MKL.CreatedOnUtc,  MKL.IsDeleted,
		COUNT(MKLINE.MigrationKitLineId) AS TotalLines, 
		SUM(CASE FSWOS.Name
				WHEN 'MigrationKitNotStarted' THEN 1
				WHEN 'MigrationKitVlanReserved' THEN 1
				WHEN 'MigrationKitModificationStarted' THEN 1
				WHEN 'MigrationKitModificationCompleted' THEN 1
				WHEN 'MigrationKitLineInformationUpdated' THEN 1
				WHEN 'MigrationKitAcsUpdated' THEN 1
				ELSE 0
			END) AS SummaryInMigration, 
		SUM(CASE FSWOS.Name
				WHEN 'MigrationKitCompleted' THEN 1
				ELSE 0
			END) AS SummaryMigrated, 
		SUM (CASE FSWOS.Name
				WHEN 'MigrationKitCancelled' THEN 1
				WHEN 'MigrationKitFailed' THEN 1
				WHEN 'MigrationKitModificationFailed' THEN 1
				ELSE 0
			END) AS SummaryInError

	FROM MigrationKitLists MKL
	JOIN MigrationKitLines MKLINE ON MKLINE.MigrationKitListId = MKL.MigrationKitListId
	LEFT JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = MKLINE.WorkOrderId
	LEFT JOIN FiberServiceWorkOrderStatuses FSWOS ON  FSWOS.FiberServiceWorkOrderStatusId = FSWO.FiberServiceWorkOrderStatusId
	WHERE MKL.MigrationKitListId = @ListId AND MKL.IsDeleted = 0
	GROUP BY MKL.MigrationKitListId, MKL.Name, MKL.FiberServiceProviderId, MKL.Description, MKL.WorkOrdersCreationStatusId, MKL.SourceFileName, MKL.CreatedOnUtc, MKL.IsDeleted
	
END

GO