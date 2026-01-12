USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'FiberServiceEmptyInterventionUpdateOperation')
    DROP PROCEDURE [dbo].[FiberServiceEmptyInterventionUpdateOperation]
GO

CREATE PROCEDURE [dbo].[FiberServiceEmptyInterventionUpdateOperation]
    @FiberServiceEmptyInterventionId INT,
    @OperationId INT
AS
BEGIN
	SET NOCOUNT ON;

    UPDATE [dbo].[FiberServiceEmptyInterventions]
    SET
        FiberServiceOperationId = @OperationId
    WHERE FiberServiceEmptyInterventionId = @FiberServiceEmptyInterventionId

END
GO
