USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'MigrationKitGetLine')
    DROP PROCEDURE [dbo].[MigrationKitGetLine]
GO

CREATE PROCEDURE [dbo].[MigrationKitGetLine]
	@LineId INT = NULL,
	@WorkOrderId INT = NULL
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
	
	WHERE (@LineId  IS NULL OR MKLINE.MigrationKitLineId = @LineId)
		AND (@WorkOrderId IS NULL OR MKLINE.WorkOrderId = @WorkOrderId)
		
END

GO