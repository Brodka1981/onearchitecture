USE [ArubaDelivery]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE  type = 'P' AND NAME = 'SetFiberServiceComplianceCommunicationExecutionStarted')
	DROP PROCEDURE [dbo].[SetFiberServiceComplianceCommunicationExecutionStarted]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceComplianceCommunicationExecutionStarted]
(
	@FiberServiceComplianceCommunicationId INT,
	@StartExecutionDateUtc  DATETIME
)
AS
BEGIN

	UPDATE FiberServiceComplianceCommunications
	SET StartExecutionDateUtc = @StartExecutionDateUtc
	WHERE FiberServiceComplianceCommunicationId = @FiberServiceComplianceCommunicationId

END
GO
