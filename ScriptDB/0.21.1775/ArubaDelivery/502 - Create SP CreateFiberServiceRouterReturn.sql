USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberServiceRouterReturn')
    DROP PROCEDURE [dbo].[CreateFiberServiceRouterReturn]
GO

CREATE PROCEDURE [dbo].[CreateFiberServiceRouterReturn]
(
    @ServiceId INT,
    @WorkOrderId INT,    
    @ProcessingStartedOnUtc DATETIME,
    @RouterReturnId INT OUTPUT

)
AS
BEGIN

    INSERT INTO FiberServiceRouterReturns (
        FiberServiceId,
        WorkOrderId,
        ProcessingStartedOnUtc
    )
    VALUES (
        @ServiceId,
        @WorkOrderId,
        @ProcessingStartedOnUtc
    )

    SET @RouterReturnId = SCOPE_IDENTITY();

END