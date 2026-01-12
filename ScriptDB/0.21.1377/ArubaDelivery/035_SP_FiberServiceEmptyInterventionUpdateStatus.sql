USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'FiberServiceEmptyInterventionUpdateStatus')
    DROP PROCEDURE [dbo].[FiberServiceEmptyInterventionUpdateStatus]
GO

CREATE PROCEDURE [dbo].[FiberServiceEmptyInterventionUpdateStatus]
    @FiberServiceEmptyInterventionId INT,
    @FiberServiceEmptyInterventionStatusId INT
AS
BEGIN
	SET NOCOUNT ON;

    UPDATE [dbo].[FiberServiceEmptyInterventions]
    SET
        FiberServiceEmptyInterventionStatusId = @FiberServiceEmptyInterventionStatusId
    WHERE FiberServiceEmptyInterventionId = @FiberServiceEmptyInterventionId

END
GO
