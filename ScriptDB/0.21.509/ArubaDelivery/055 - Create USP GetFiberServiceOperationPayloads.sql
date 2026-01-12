USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceOperationPayloads')
	DROP PROCEDURE [dbo].[GetFiberServiceOperationPayloads]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceOperationPayloads]
(
    @OperationId INT
)
AS
BEGIN

    SELECT
        RequestPayload,
        RequestContent,
        RequestSuccess,
        ResponsePayload,
        ResponseContent,
        ResponseSuccess,
        ProcessingDetails,
        ProcessingSuccess
    FROM FiberServiceOperations
    WHERE FiberServiceOperationId = @OperationId

END