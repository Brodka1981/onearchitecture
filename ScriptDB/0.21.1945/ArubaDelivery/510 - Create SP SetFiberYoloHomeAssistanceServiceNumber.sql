USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberYoloHomeAssistanceServiceNumber')
    DROP PROCEDURE [dbo].[SetFiberYoloHomeAssistanceServiceNumber]
GO

CREATE PROCEDURE [dbo].[SetFiberYoloHomeAssistanceServiceNumber]
(
    @AdditionalServiceId INT,
    @ServiceNumber VARCHAR(50)
)
AS
BEGIN

    UPDATE FiberYoloHomeAssistanceServices
    SET ServiceNumber = @ServiceNumber
    WHERE AdditionalServiceId = @AdditionalServiceId

END