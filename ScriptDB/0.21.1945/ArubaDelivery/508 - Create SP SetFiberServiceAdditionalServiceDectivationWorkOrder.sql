USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAdditionalServiceDectivationWorkOrder')
    DROP PROCEDURE [dbo].[SetFiberServiceAdditionalServiceDectivationWorkOrder]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAdditionalServiceDectivationWorkOrder]
(
    @AdditionalServiceId INT,
    @WorkOrderId INT
)
AS
BEGIN

    UPDATE FiberServiceAdditionalServices
    SET DeactivationWorkOrderId = @WorkOrderId
    WHERE FiberServiceAdditionalServiceId = @AdditionalServiceId

END