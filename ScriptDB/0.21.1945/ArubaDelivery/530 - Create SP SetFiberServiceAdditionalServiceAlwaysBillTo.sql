USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAdditionalServiceAlwaysBillTo')
    DROP PROCEDURE [dbo].[SetFiberServiceAdditionalServiceAlwaysBillTo]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAdditionalServiceAlwaysBillTo]
(
    @AdditionalServiceId INT,
    @AlwaysBillToDate DATETIME
)
AS
BEGIN

    UPDATE FiberServiceAdditionalServices
    SET AlwaysBillToDate = @AlwaysBillToDate
    WHERE FiberServiceAdditionalServiceId = @AdditionalServiceId

END