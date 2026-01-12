USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'MigrationKitGetMigrationLines')
    DROP PROCEDURE [dbo].[MigrationKitGetMigrationLines]
GO

CREATE PROCEDURE [dbo].[MigrationKitGetMigrationLines]
	@ListId INT ,
	@ServiceId INT = NULL,
	@ServiceStatus INT = NULL,
	@MigrationStatus INT = NULL,
	@RegionId INT = NULL,
	@ProvinceCode VARCHAR(64) = NULL,
	@Pop VARCHAR(100) = NULL,
	@SourceKit VARCHAR(100) = NULL,
	@SourceSvlan INT = NULL,
	@SourceCvlan INT = NULL,
	@TargetKit VARCHAR(100) = NULL,
	@TargetSvlan INT = NULL,
	@TargetCvlan INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
	
	SELECT 
		MKL.MigrationKitListId, MKLINE.MigrationKitLineId, MKLINE.FiberServiceId, FS.ConnectivityServiceStatusId,
		MKLINE.WorkOrderId, FSWO.FiberServiceWorkOrderStatusId, FSO_Last.FiberServiceOperationId, FSO_Last.ProcessingAttempt, MKLINE.RegionId, MKLINE.ProvinceCode, MKLINE.Pop, 
		MKLINE.SourceKit, MKLINE.SourceSvlan, MKLINE.SourceCvlan, 
		MKLINE.TargetKit, MKLINE.TargetSvlan, MKLINE.TargetCvlan, MKLINE.LastModifiedOnUtc, MKLINE.LastModifiedByUser,
		MKLINE.CreatedOnUtc, MKLINE.CreatedByUser
		
	FROM MigrationKitLists MKL
	JOIN MigrationKitLines MKLINE ON MKLINE.MigrationKitListId = MKL.MigrationKitListId
	JOIN FiberServices FS ON FS.ServiceId = MKLINE.FiberServiceId
	
	LEFT JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = MKLINE.WorkOrderId
	
	OUTER APPLY (SELECT TOP 1 FiberServiceOperationId, ProcessingAttempt FROM FiberServiceOperations FSOP WHERE FSOP.FiberServiceWorkOrderId = FSWO.FiberServiceWorkOrderId ORDER BY FSOP.FiberServiceOperationId DESC) FSO_Last	
		
	WHERE MKL.MigrationKitListId = @ListId AND MKL.IsDeleted = 0
		AND (@ServiceId IS NULL OR MKLINE.FiberServiceId = @ServiceId)
		AND (@ServiceStatus IS NULL OR FS.ConnectivityServiceStatusId = @ServiceStatus)
		AND (@MigrationStatus IS NULL OR COALESCE(FSWO.FiberServiceWorkOrderStatusId,69) = @MigrationStatus)
		AND (@RegionId IS NULL OR MKLINE.RegionId = @RegionId)
		AND (@ProvinceCode IS NULL OR MKLINE.ProvinceCode = @ProvinceCode)
		AND (@Pop IS NULL OR MKLINE.Pop = @Pop)
		AND (@SourceKit IS NULL OR MKLINE.SourceKit = @SourceKit)
		AND (@SourceSvlan IS NULL OR MKLINE.SourceSvlan = @SourceSvlan)
		AND (@SourceCvlan IS NULL OR MKLINE.SourceCvlan = @SourceCvlan)
		AND (@TargetKit IS NULL OR MKLINE.TargetKit = @TargetKit)
		AND (@TargetSvlan IS NULL OR MKLINE.TargetSvlan = @TargetSvlan)
		AND (@TargetCvlan IS NULL OR MKLINE.TargetCvlan = @TargetCvlan)
	ORDER BY MKLINE.MigrationKitLineId
		
END

GO