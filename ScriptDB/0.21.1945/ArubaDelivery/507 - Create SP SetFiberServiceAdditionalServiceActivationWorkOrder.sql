USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAdditionalServiceActivationWorkOrder')
    DROP PROCEDURE [dbo].[SetFiberServiceAdditionalServiceActivationWorkOrder]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAdditionalServiceActivationWorkOrder]
(
    @AdditionalServiceId INT,
    @WorkOrderId INT
)
AS
BEGIN

    UPDATE FiberServiceAdditionalServices
    SET ActivationWorkOrderId = @WorkOrderId
    WHERE FiberServiceAdditionalServiceId = @AdditionalServiceId

END