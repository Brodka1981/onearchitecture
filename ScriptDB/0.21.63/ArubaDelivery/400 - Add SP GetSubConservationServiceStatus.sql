SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'GetSubConservationServiceStatus') AND type IN (N'P'))
BEGIN
	DROP PROCEDURE [dbo].GetSubConservationServiceStatus
END
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].GetSubConservationServiceStatus
(
	@ServiceID INT,
	
	@ErrorDesc VARCHAR(500) = NULL OUTPUT,
	@ReturnValue INT = NULL OUTPUT
)
AS
BEGIN
	DECLARE @_ReturnError INT


	IF (@ServiceID IS NULL OR @ServiceID <= 0)
		BEGIN
			SET @errorDesc = 'ServiceID can not be null.'
			SET @returnValue = -1
			RETURN
		END

	SELECT ss.[ServiceStatusID], ss.[Name] 
		FROM [ServiceStatuses] ss
		WHERE ss.ServiceStatusID = (SELECT s.ServiceStatusID FROM services s
			WHERE s.ServiceID = @ServiceID)

END
GO

COMMIT TRAN