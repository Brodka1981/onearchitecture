USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceSupportType')
    DROP PROCEDURE [dbo].[SetFiberServiceSupportType]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceSupportType]
(
    @ServiceId INT,
    @SupportTypeId INT
)
AS
BEGIN

    UPDATE FiberServices
    SET SupportTypeId = @SupportTypeId
    WHERE ServiceId = @ServiceId

END