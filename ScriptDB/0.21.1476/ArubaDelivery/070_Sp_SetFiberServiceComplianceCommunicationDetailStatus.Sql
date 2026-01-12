USE [ArubaDelivery]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE  type = 'P' AND NAME = 'SetFiberServiceComplianceCommunicationDetailStatus')
    DROP PROCEDURE [dbo].[SetFiberServiceComplianceCommunicationDetailStatus]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceComplianceCommunicationDetailStatus]
(
    @FiberServiceComplianceCommunicationDetailId INT,
    @FiberServiceComplianceCommunicationDetailStatusId INT,
    @SendErrorMessage VARCHAR(MAX) = NULL,
    @SendAtUtc DATETIME = NULL
)
AS
BEGIN

    UPDATE FiberServiceComplianceCommunicationDetails
    SET FiberServiceComplianceCommunicationDetailStatusId = @FiberServiceComplianceCommunicationDetailStatusId,
        SendAtUtc = @SendAtUtc,
        SendErrorMessage = @SendErrorMessage
    WHERE FiberServiceComplianceCommunicationDetailId = @FiberServiceComplianceCommunicationDetailId

END
GO
