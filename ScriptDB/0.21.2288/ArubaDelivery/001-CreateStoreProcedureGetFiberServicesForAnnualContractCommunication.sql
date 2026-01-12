USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[GetFiberServicesForAnnualContractCommunication]
AS
BEGIN
	
SELECT MIN(FS.ServiceId) AS ServiceId
	FROM FiberServices FS
	JOIN Services S ON S.ServiceId = FS.ServiceId
	JOIN ConnectivityServiceStatuses CSS ON CSS.ConnectivityServiceStatusId = FS.ConnectivityServiceStatusId
	JOIN FiberServiceTypes FT ON FT.Id = FS.FiberServiceType
	WHERE CSS.[Name] = 'Active'
		AND FT.DefaultContractDurationMonths > 12
	GROUP BY S.CustomerId 

END

GO


