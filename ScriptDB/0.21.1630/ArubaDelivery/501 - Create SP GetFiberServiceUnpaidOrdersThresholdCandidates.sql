USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceUnpaidOrdersThresholdCandidates')
    DROP PROCEDURE [dbo].[GetFiberServiceUnpaidOrdersThresholdCandidates]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceUnpaidOrdersThresholdCandidates]
(
    @AlertCode VARCHAR(255)
)
AS
BEGIN

	DECLARE @CandidateCustomers TABLE (CustomerId INT)
	DECLARE @SentAlerts TABLE (CustomerId INT, LastAlertDate DATETIME)

	INSERT INTO @CandidateCustomers
	SELECT S.CustomerID
	FROM FiberServices FS
	JOIN Services S ON S.ServiceID = FS.ServiceId
	JOIN ConnectivityServiceStatuses CSS ON CSS.ConnectivityServiceStatusId = FS.ConnectivityServiceStatusId
	WHERE CSS.[Name] IN ('Active', 'Suspended')
	GROUP BY S.CustomerID
	HAVING COUNT(1) > 1 -- customers that have more than 1 active fiber

	INSERT INTO @SentAlerts
	SELECT S.CustomerID, CAST(MAX(R.ProcessedOnUtc) AS DATE)
	FROM FiberServiceReminders R
	JOIN Services S ON S.ServiceID = R.FiberServiceId
	JOIN @CandidateCustomers CC ON CC.CustomerId = S.CustomerID
	WHERE R.ReminderCode = @AlertCode
	GROUP BY S.CustomerID

	SELECT 
		S.CustomerID,
		S.LoginID,
		S.[Login],
		FS.ServiceId,
		SA.LastAlertDate
	FROM FiberServices FS
	JOIN Services S ON S.ServiceID = FS.ServiceId
	JOIN ConnectivityServiceStatuses CSS ON CSS.ConnectivityServiceStatusId = FS.ConnectivityServiceStatusId
	JOIN @CandidateCustomers CC ON CC.CustomerId = S.CustomerID
	LEFT JOIN @SentAlerts SA ON SA.CustomerId = S.CustomerID
	WHERE CSS.[Name] IN ('Active', 'Suspended')

END
