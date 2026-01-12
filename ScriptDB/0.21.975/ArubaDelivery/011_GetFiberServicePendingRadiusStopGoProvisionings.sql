USE [ArubaDelivery]
GO
/****** Object: StoredProcedure [dbo].[GetStopGoToProcessOnRadius] Script Date: 20/12/2021 11:35:37 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetStopGoToProcessOnRadius')
    DROP PROCEDURE [dbo].[GetStopGoToProcessOnRadius]
GO
CREATE PROCEDURE [dbo].[GetStopGoToProcessOnRadius]
AS
BEGIN
DECLARE @DateToday DATE = GETUTCDATE();
DECLARE @ToActivateStatus INT = 1;
DECLARE @ToDeactivateStatus INT = 2;
DECLARE @RadiusDeactivationSuccessed INT = 41;
DECLARE @RadiusDeactivateCode NVARCHAR(6) = 'ARU_04';
SELECT SG.FiberServiceStopGoID as StopGoId,
FS.ServiceId,
SG.StartDateOnUtc,
SG.EndDateOnUtc,
@ToActivateStatus as RadiusOperation,
FS.OFServiceId,
@RadiusDeactivateCode as RadiusProfileCode,
SG.CancellationDateOnUtc
FROM FiberServices FS JOIN FiberServiceStopGo SG ON FS.ServiceId = SG.ServiceID
JOIN FiberServiceProfiles FSP ON (SG.FiberServiceProfileID = FSP.FiberServiceProfileId)
WHERE CONVERT(DATE, SG.StartDateOnUtc) <= @DateToday AND RadiusProcessedDateOnUtc IS NULL

UNION

SELECT SG.FiberServiceStopGoID as StopGoId,
FS.ServiceId,
SG.StartDateOnUtc,
SG.EndDateOnUtc,
@ToDeactivateStatus as RadiusOperation,
FS.OFServiceId,
FSP.RadiusProfile as RadiusProfileCode,
SG.CancellationDateOnUtc
FROM FiberServices FS JOIN FiberServiceStopGo SG ON FS.ServiceId = SG.ServiceID
JOIN FiberServiceProfiles FSP ON (SG.FiberServiceProfileID = FSP.FiberServiceProfileId)
WHERE (CONVERT(DATE, SG.EndDateOnUtc) <= @DateToday OR CONVERT(DATE, SG.CancellationDateOnUtc) <= @DateToday)
AND RadiusProcessedDateOnUtc IS NOT NULL
AND RadiusProcessedResponse = @RadiusDeactivationSuccessed
END