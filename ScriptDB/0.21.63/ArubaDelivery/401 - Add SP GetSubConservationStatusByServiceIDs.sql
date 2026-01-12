SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'GetSubConservationStatusByServiceIDs') AND type IN (N'P'))
BEGIN
	DROP PROCEDURE [dbo].GetSubConservationStatusByServiceIDs
END
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].GetSubConservationStatusByServiceIDs
(
	@ServiceIDs varchar(255)
)
AS
BEGIN
	
	SELECT ss.[ServiceStatusID], ss.[Name] 
		FROM [ServiceStatuses] ss
		WHERE ss.ServiceStatusID = (SELECT s.ServiceStatusID FROM services s
			WHERE s.ServiceID IN (SELECT Item FROM dbo.fn_SplitString(@ServiceIDs, ',')))

END
GO

COMMIT TRAN