USE [ArubaDelivery]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE  type = 'P' AND NAME = 'SetFiberServiceComplianceCommunicationStatus')
	DROP PROCEDURE [dbo].[SetFiberServiceComplianceCommunicationStatus]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceComplianceCommunicationStatus]
(
	@FiberServiceComplianceCommunicationId INT,
	@FiberServiceComplianceCommunicationStatusId INT,
	@ErrorMessage varchar(MAX) = NULL
)
AS
BEGIN

	UPDATE FiberServiceComplianceCommunications
	SET FiberServiceComplianceCommunicationStatusId = @FiberServiceComplianceCommunicationStatusId,
		ErrorMessage = @ErrorMessage
	WHERE FiberServiceComplianceCommunicationId = @FiberServiceComplianceCommunicationId

END
GO
