USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceInternalStatus')
	DROP PROCEDURE [dbo].[SetFiberServiceInternalStatus]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceInternalStatus]
(
	@ServiceId INT,
	@ServiceStatusId INT,
	@ModifiedOnUtc DATETIME
)
AS
BEGIN

	DECLARE @currentServiceStatusId INT = (SELECT ServiceStatusID FROM Services WHERE ServiceID = @ServiceId)

	IF @ServiceStatusId <> @currentServiceStatusId
	BEGIN

		-- HISTORIZE SERVICE
		DECLARE @HistoryBy VARCHAR(50) = 'SetFiberServiceInternalStatus' 
		EXEC USP_InsertServicesHistory @ServiceID, @HistoryBy

		UPDATE Services
		SET ServiceStatusID = @ServiceStatusId, ModifiedOnUtc = @ModifiedOnUtc
		WHERE ServiceId = @ServiceId

	END

END