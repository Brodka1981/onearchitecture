USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAdditionalServiceAlwaysBillFrom')
    DROP PROCEDURE [dbo].[SetFiberServiceAdditionalServiceAlwaysBillFrom]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAdditionalServiceAlwaysBillFrom]
(
    @AdditionalServiceId INT,
    @AlwaysBillFromDate DATETIME
)
AS
BEGIN

    UPDATE FiberServiceAdditionalServices
    SET AlwaysBillFromDate = @AlwaysBillFromDate
    WHERE FiberServiceAdditionalServiceId = @AdditionalServiceId

END