USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceComplianceCommunications')
    DROP PROCEDURE [dbo].[GetFiberServiceComplianceCommunications]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceComplianceCommunications]
(
	@FiberServiceComplianceCommunicationStatusId INT = NULL
)
AS
BEGIN

	SELECT
        FSCC.FiberServiceComplianceCommunicationId,
        FSCC.FiberServiceComplianceCommunicationStatusId,
        FSCC.Year,
        FSCC.StartExecutionDateUtc,
        FSCC.ErrorMessage

    FROM FiberServiceComplianceCommunications FSCC

    WHERE 1 = 1 AND
        (@FiberServiceComplianceCommunicationStatusId IS NULL OR FSCC.FiberServiceComplianceCommunicationStatusId = @FiberServiceComplianceCommunicationStatusId)

END
GO
