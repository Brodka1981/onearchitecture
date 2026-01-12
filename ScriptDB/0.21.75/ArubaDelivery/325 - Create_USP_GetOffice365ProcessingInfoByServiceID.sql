SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_GetOffice365ProcessingInfoByServiceID')
   EXEC('CREATE PROCEDURE USP_GetOffice365ProcessingInfoByServiceID AS BEGIN SET NOCOUNT ON; END')
GO


ALTER PROCEDURE USP_GetOffice365ProcessingInfoByServiceID
	@ServiceID Int
AS
BEGIN
	
	/*
		It retrieves the ServiceOrdersToProcess info from the given SERVICEID 
		Orders already processed are exluded
		When there are more than 1 order to be processed it gets only the last one
		[the other orders being cancelled]
	*/  
	SELECT TOP 1
			 s.ServiceId
		   , sp.OrderId
		   , s.ServiceStatusID
		   , sp.ProcessingStartedOn
		   , sp.Processed
		   , sp.InProcessing
		   , sp.ProcessedDate
		   , sp.LastPeekedOn
		   , sp.PeekedRetries
		   , sp.FailedRetries
		   , sp.Success
	FROM Services s
		INNER JOIN Office365Services os ON os.ServiceID = s.ServiceId
		INNER JOIN ServiceStatuses status ON status.ServiceStatusID = s.ServiceStatusID
		LEFT OUTER JOIN ServiceOrdersToProcess sp ON s.ServiceID = sp.ServiceId
		WHERE s.ServiceId = @ServiceID
			  AND sp.Processed <> 1
	ORDER BY 1 DESC
 
END

GO

COMMIT
GO