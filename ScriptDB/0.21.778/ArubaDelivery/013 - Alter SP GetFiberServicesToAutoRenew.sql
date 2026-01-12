USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServicesToAutoRenew')
    DROP PROCEDURE [dbo].[GetFiberServicesToAutoRenew]
GO

CREATE PROCEDURE [dbo].[GetFiberServicesToAutoRenew]
    @DayBeforeExpire INT
AS
BEGIN
 
    SET NOCOUNT ON     
 
    SELECT
        FiberServices.ServiceId ServiceId,
        CAST(Services.ExpiresOnUtc AS DATE) [ExpireDate],
        (CASE WHEN FiberServices.AutoRenewFrequency > 0 THEN FiberServices.AutoRenewFrequency ELSE FiberServices.Duration END) AS AutoRenewFrequencyDuration,
        FiberServices.PendingRenewOrderId,
        Services.CustomerID,
        Services.LoginID,
        Services.Login
    FROM FiberServices
    JOIN Services ON Services.ServiceID = FiberServices.ServiceID
    WHERE Services.ActivatedOnUtc IS NOT NULL
        AND CAST(Services.ExpiresOnUtc AS DATE) <= CAST(DATEADD(d, @DayBeforeExpire, GETUTCDATE()) AS DATE)
        AND FiberServices.ConnectivityServiceStatusId <> 7 -- Deactivated
 
END