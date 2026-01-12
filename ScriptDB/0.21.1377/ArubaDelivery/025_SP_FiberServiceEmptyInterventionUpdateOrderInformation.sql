USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'FiberServiceEmptyInterventionUpdateOrderInformation')
    DROP PROCEDURE [dbo].[FiberServiceEmptyInterventionUpdateOrderInformation]
GO

CREATE PROCEDURE [dbo].[FiberServiceEmptyInterventionUpdateOrderInformation]
    @FiberServiceEmptyInterventionId INT,
    @OrderId INT,
    @OrderCreationDateUtc DATETIME
AS
BEGIN
	SET NOCOUNT ON;

    UPDATE [dbo].[FiberServiceEmptyInterventions]
    SET
        OrderId = @OrderId,
        OrderCreationDateUtc = @OrderCreationDateUtc
    WHERE FiberServiceEmptyInterventionId = @FiberServiceEmptyInterventionId

END
GO
