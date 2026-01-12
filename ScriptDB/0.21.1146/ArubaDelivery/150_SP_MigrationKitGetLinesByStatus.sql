USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'MigrationKitGetLinesByStatus')
    DROP PROCEDURE [dbo].[MigrationKitGetLinesByStatus]
GO

CREATE PROCEDURE [dbo].[MigrationKitGetLinesByStatus]
	@FiberServiceWorkOrderStatusId INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
	
	SELECT 
		MKLINE.MigrationKitLineId, MKLINE.MigrationKitListId, MKLINE.FiberServiceId, MKLINE.WorkOrderId, FSWO.FiberServiceWorkOrderStatusId,
		MKLINE.RegionId, MKLINE.ProvinceCode, MKLINE.Pop,
		MKLINE.SourceKit, MKLINE.SourceSvlan, MKLINE.SourceCvlan,
		MKLINE.TargetKit, MKLINE.TargetSvlan, MKLINE.TargetCvlan,
		MKLINE.CreatedOnUtc, MKLINE.CreatedByUser, MKLINE.LastModifiedOnUtc, MKLINE.LastModifiedByUser
		
	FROM MigrationKitLines MKLINE 	
	LEFT JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = MKLINE.WorkOrderId
	
	WHERE FSWO.FiberServiceWorkOrderStatusId = @FiberServiceWorkOrderStatusId
		
END

GO