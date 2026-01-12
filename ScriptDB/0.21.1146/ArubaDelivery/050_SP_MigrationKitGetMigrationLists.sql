USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'MigrationKitGetMigrationLists')
    DROP PROCEDURE [dbo].[MigrationKitGetMigrationLists]
GO

CREATE PROCEDURE [dbo].[MigrationKitGetMigrationLists]
	@Name VARCHAR(100) = NULL,
	@ProviderId INT = NULL,
	@CreationDate DATETIME = NULL,
	@LineServiceID INT = NULL,
	@LineMigrationStatus INT = NULL,
	@LineRegionId INT = NULL,
	@LineProviceCode VARCHAR(64) = NULL,
	@LinePop VARCHAR(100) = NULL,
	@LineSourceKit VARCHAR(100) = NULL,
	@LineSourceSvlan INT = NULL,
	@LineSourceCvlan INT = NULL,
	@LineTargetKit VARCHAR(100) = NULL,
	@LineTargetSvlan INT = NULL,
	@LineTargetCvlan INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
		MKL.MigrationKitListId, MKL.Name, MKL.FiberServiceProviderId, MKL.Description, 
		MKL.WorkOrdersCreationStatusId, MKL.CreatedOnUtc, 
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
		SUM(CASE FSWOS.Name
				WHEN 'MigrationKitCancelled' THEN 1
				WHEN 'MigrationKitFailed' THEN 1
				WHEN 'MigrationKitModificationFailed' THEN 1
				ELSE 0
			END) AS SummaryInError

	FROM MigrationKitLists MKL
	JOIN MigrationKitLines MKLINE ON MKLINE.MigrationKitListId = MKL.MigrationKitListId
	LEFT JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = MKLINE.WorkOrderId
	LEFT JOIN FiberServiceWorkOrderStatuses FSWOS ON  FSWOS.FiberServiceWorkOrderStatusId = FSWO.FiberServiceWorkOrderStatusId
	WHERE MKL.IsDeleted = 0
		AND (@Name IS NULL OR  MKL.Name like @Name)
		AND (@ProviderId IS NULL OR MKL.FiberServiceProviderId = @ProviderId)
		AND (@CreationDate IS NULL OR CAST(MKL.CreatedOnUtc AS DATE) = CAST(@CreationDate AS DATE))
		AND EXISTS (SELECT 1
					FROM MigrationKitLines MKLSub
					LEFT JOIN FiberServiceWorkOrders FSWOSub ON FSWOSub.FiberServiceWorkOrderId = MKLSub.WorkOrderId
					WHERE MKLSub.MigrationKitListId = MKL.MigrationKitListId
						AND (@LineServiceID IS NULL OR MKLSub.FiberServiceId = @LineServiceID)
						AND (@LineMigrationStatus IS NULL OR COALESCE(FSWOSub.FiberServiceWorkOrderStatusId, 69) = @LineMigrationStatus)
						AND (@LineRegionId IS NULL OR MKLSub.RegionId = @LineRegionId)
						AND (@LineProviceCode IS NULL OR MKLSub.ProvinceCode = @LineProviceCode)
						AND (@LinePop IS NULL OR MKLSub.Pop like '%'+REPLACE(@LinePop, '_', '!_')+'%' ESCAPE '!')
						AND (@LineSourceKit IS NULL OR MKLSub.SourceKit = @LineSourceKit)
						AND (@LineSourceSvlan IS NULL OR MKLSub.SourceSvlan = @LineSourceSvlan)
						AND (@LineSourceCvlan IS NULL OR MKLSub.SourceCvlan = @LineSourceCvlan)
						AND (@LineTargetKit IS NULL OR MKLSub.TargetKit = @LineTargetKit)
						AND (@LineTargetSvlan IS NULL OR MKLSub.TargetSvlan = @LineTargetSvlan)
						AND (@LineTargetCvlan IS NULL OR MKLSub.TargetCvlan = @LineTargetCvlan)
				)
	GROUP BY MKL.MigrationKitListId, MKL.Name, MKL.FiberServiceProviderId, MKL.Description, MKL.WorkOrdersCreationStatusId, MKL.CreatedOnUtc
	ORDER BY MKL.MigrationKitListId DESC

END

GO