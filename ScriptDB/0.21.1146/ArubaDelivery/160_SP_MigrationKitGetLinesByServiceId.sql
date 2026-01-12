USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'MigrationKitGetLinesByServiceId')
    DROP PROCEDURE [dbo].[MigrationKitGetLinesByServiceId]
GO

CREATE PROCEDURE [dbo].[MigrationKitGetLinesByServiceId]
	@ServiceId INT
AS
BEGIN
	SET NOCOUNT ON;
	
	SELECT 
		MKLINE.MigrationKitListId, MKLINE.MigrationKitLineId, MKLINE.FiberServiceId,
		MKLINE.WorkOrderId, FSWO.FiberServiceWorkOrderStatusId 
		
	FROM MigrationKitLines MKLINE
	JOIN MigrationKitLists MKL ON MKL.MigrationKitListId = MKLINE.MigrationKitListId
	
	LEFT JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = MKLINE.WorkOrderId
			
	WHERE MKLINE.FiberServiceId = @ServiceId AND MKL.IsDeleted = 0
	
END