SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_GetProcessingErrorServiceOrders')
   EXEC('DROP PROCEDURE USP_GetProcessingErrorServiceOrders')
GO

EXEC('CREATE PROCEDURE USP_GetProcessingErrorServiceOrders AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_GetProcessingErrorServiceOrders
	@ProvisioningTypeID INT
AS
BEGIN
	
SELECT	s.OrderID
		FROM Services s
		INNER JOIN ServiceOrderProcessingErrors se ON se.ServiceId = s.ServiceID 

		WHERE s.ServiceStatusID = 1 --Activating
		AND ProvisioningTypeID = @ProvisioningTypeID
		GROUP BY s.OrderID 
		HAVING DATEADD(HH, 4, GETUTCDATE()) > MIN(se.CreatedOnUtc)
	
END

GO

COMMIT
GO