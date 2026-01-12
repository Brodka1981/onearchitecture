USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAdditionalServiceChanged')
    DROP PROCEDURE [dbo].[SetFiberServiceAdditionalServiceChanged]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAdditionalServiceChanged]
(
    @AdditionalServiceId INT,
    @LastChangeId INT,
    @Result INT OUTPUT
)
AS
BEGIN

    UPDATE FiberServiceAdditionalServices
    SET @Result = LastChangeId = LastChangeId + 1
    WHERE FiberServiceAdditionalServiceId = @AdditionalServiceId AND LastChangeId = @LastChangeId

END