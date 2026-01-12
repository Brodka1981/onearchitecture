USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceFastwebBulkOrdersToExport')
    DROP PROCEDURE [dbo].GetFiberServiceFastwebBulkOrdersToExport
GO

CREATE PROCEDURE [dbo].[GetFiberServiceFastwebBulkOrdersToExport]
AS
BEGIN

    SELECT
		FSFBP.ServiceId,
		FSFBP.OLORequestId,
		FSFBP.WorkOrderId,
    	FSFBP.FiberServiceFastwebBulkRequestFileId,
		FSFBP.FiberServiceFastwebBulkResponseFileId,
        FSFBRQF.FileName AS RequestFileName,
        FSFBRQF.FileNamePrefix AS RequestFileNamePrefix,
        FSFBRSF.FileName AS ResponseFileName,
        FSFBRSF.FileNamePrefix AS ResponseFileNamePrefix,
        FSFBRSF.FiberServiceFastwebBulkFileTypeId

    FROM FiberServiceFastwebBulkProvisionings FSFBP
	JOIN FiberServiceWorkOrders WO ON WO.FiberServiceWorkOrderId = FSFBP.WorkOrderId
    LEFT JOIN FiberServiceFastwebBulkRequestFiles FSFBRQF ON FSFBRQF.FiberServiceFastwebBulkRequestFileId = FSFBP.FiberServiceFastwebBulkRequestFileId
    LEFT JOIN FiberServiceFastwebBulkResponseFiles FSFBRSF ON FSFBRSF.FiberServiceFastwebBulkResponseFileId = FSFBP.FiberServiceFastwebBulkResponseFileId

    WHERE WO.FiberServiceWorkOrderStatusId = 81 --FastwebBulkProvisioningFiberServiceCreated

END
GO
