USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberYoloProvisioningResultFilenames')
    DROP PROCEDURE [dbo].[GetFiberYoloProvisioningResultFilenames]
GO

CREATE PROCEDURE [dbo].[GetFiberYoloProvisioningResultFilenames]
(
    @Filename NVARCHAR(100) = NULL
)
AS
BEGIN

    SELECT DISTINCT
        ResultFilename
    FROM FiberYoloProvisioningRequests
    WHERE @Filename IS NULL OR ResultFilename = @Filename

END