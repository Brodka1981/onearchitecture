USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceIds')
    DROP PROCEDURE [dbo].[GetFiberServiceIds]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceIds]
(
    @ServiceId INT = NULL,
    @OFResourceId VARCHAR(50) = NULL,
    @OFServiceId VARCHAR(50) = NULL,
    @CosCode VARCHAR(3) = NULL,
    @FWe2eId VARCHAR(50) = NULL,
    @IncludeDismissedExternalIds BIT = 1
)
AS
BEGIN

    SELECT 
        ServiceId,
        OFResourceId,
        OFServiceId,
        CosCode,
        FWe2eId
    FROM FiberServices
    WHERE 
        (@ServiceId IS NULL OR ServiceId = @ServiceId)
        AND (@OFResourceId IS NULL OR OFResourceId = @OFResourceId)
        AND (@OFServiceId IS NULL OR OFServiceId = @OFServiceId)
        AND (@CosCode IS NULL OR CosCode = @CosCode)
        AND (@FWe2eId IS NULL OR FWe2eId = @FWe2eId)
        AND (@IncludeDismissedExternalIds = 1 OR AreExternalIdsDismissed = 0)

END