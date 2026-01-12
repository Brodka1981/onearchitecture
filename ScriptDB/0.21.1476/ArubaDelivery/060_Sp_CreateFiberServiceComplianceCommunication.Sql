USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberServiceComplianceCommunication')
    DROP PROCEDURE [dbo].[CreateFiberServiceComplianceCommunication]
GO

CREATE PROCEDURE [dbo].[CreateFiberServiceComplianceCommunication]
(
	@Year INT
)
AS
BEGIN

	INSERT INTO FiberServiceComplianceCommunications (FiberServiceComplianceCommunicationStatusId, Year) VALUES
		(2, @Year)

	DECLARE @FiberServiceComplianceCommunicationId INT;
	SET @FiberServiceComplianceCommunicationId = SCOPE_IDENTITY();
	SELECT @FiberServiceComplianceCommunicationId AS FiberServiceComplianceCommunicationId

END
GO
