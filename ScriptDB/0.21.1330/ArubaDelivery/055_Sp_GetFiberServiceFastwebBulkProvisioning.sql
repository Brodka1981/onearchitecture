USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceFastwebBulkProvisioning')
    DROP PROCEDURE [dbo].GetFiberServiceFastwebBulkProvisioning
GO

CREATE PROCEDURE [dbo].[GetFiberServiceFastwebBulkProvisioning]
(
    @ServiceId INT = NULL,
    @OLORequestId VARCHAR(100) = NULL,
    @FiberServiceFastwebBulkRequestFileId INT = NULL,
    @FiberServiceFastwebBulkResponseFileId INT = NULL
)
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
    LEFT JOIN FiberServiceFastwebBulkRequestFiles FSFBRQF ON FSFBRQF.FiberServiceFastwebBulkRequestFileId = FSFBP.FiberServiceFastwebBulkRequestFileId
    LEFT JOIN FiberServiceFastwebBulkResponseFiles FSFBRSF ON FSFBRSF.FiberServiceFastwebBulkResponseFileId = FSFBP.FiberServiceFastwebBulkResponseFileId

    WHERE 1 = 1
        AND (@ServiceId IS NULL OR FSFBP.ServiceId = @ServiceId)
        AND (@OLORequestId IS NULL OR FSFBP.OLORequestId = @OLORequestId)
        AND (@FiberServiceFastwebBulkRequestFileId IS NULL OR FSFBP.FiberServiceFastwebBulkRequestFileId = @FiberServiceFastwebBulkRequestFileId)
        AND (@FiberServiceFastwebBulkResponseFileId IS NULL OR FSFBP.FiberServiceFastwebBulkResponseFileId = @FiberServiceFastwebBulkResponseFileId)

END
GO
