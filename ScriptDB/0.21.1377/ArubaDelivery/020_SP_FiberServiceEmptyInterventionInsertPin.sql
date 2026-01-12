USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'FiberServiceEmptyInterventionInsertPin')
    DROP PROCEDURE [dbo].[FiberServiceEmptyInterventionInsertPin]
GO

CREATE PROCEDURE [dbo].[FiberServiceEmptyInterventionInsertPin]
    @WorkOrderId INT,
    @Pin VARCHAR(10),
    @OperatorReason VARCHAR(1000),
    @FiberServiceEmptyInterventionStatusId INT,
    @CreationDateUtc DATETIME,
    @CreatedBy VARCHAR(50)
AS
BEGIN
	SET NOCOUNT ON;

    DECLARE @FiberServiceEmptyInterventionId INT;

    INSERT INTO [dbo].[FiberServiceEmptyInterventions] (FiberServiceWorkOrderId, Pin, FiberServiceEmptyInterventionStatusId, CreationDateUtc, CreatedBy, OperatorReason)
    VALUES (@WorkOrderId, @Pin, @FiberServiceEmptyInterventionStatusId, @CreationDateUtc, @CreatedBy, @OperatorReason)

    SET @FiberServiceEmptyInterventionId = SCOPE_IDENTITY();

    SELECT @FiberServiceEmptyInterventionId AS FiberServiceEmptyInterventionId

END
GO
