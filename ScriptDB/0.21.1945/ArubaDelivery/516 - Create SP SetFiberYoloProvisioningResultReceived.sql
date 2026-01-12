USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberYoloProvisioningResultReceived')
    DROP PROCEDURE [dbo].[SetFiberYoloProvisioningResultReceived]
GO

CREATE PROCEDURE [dbo].[SetFiberYoloProvisioningResultReceived]
(
    @RequestId INT,
    @ReceivedOnUtc DATETIME,
    @Filename NVARCHAR(100),
    @IsSuccess BIT,
    @Reason NVARCHAR(255)
)
AS
BEGIN

    UPDATE FiberYoloProvisioningRequests
    SET 
        ResultReceivedOnUtc = @ReceivedOnUtc,
        ResultFilename = @Filename,
        ResultSuccess = @IsSuccess,
        ResultReason = @Reason,
        ResultNotifiedOnUtc = NULL
    WHERE RequestId = @RequestId

END