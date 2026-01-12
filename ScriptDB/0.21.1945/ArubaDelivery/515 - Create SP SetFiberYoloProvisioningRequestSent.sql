USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberYoloProvisioningRequestSent')
    DROP PROCEDURE [dbo].[SetFiberYoloProvisioningRequestSent]
GO

CREATE PROCEDURE [dbo].[SetFiberYoloProvisioningRequestSent]
(
    @RequestId INT,
    @SentOnUtc DATETIME,
    @Filename NVARCHAR(100)
)
AS
BEGIN

    UPDATE FiberYoloProvisioningRequests
    SET 
        RequestSentOnUtc = @SentOnUtc,
        RequestFilename = @Filename
    WHERE RequestId = @RequestId

END