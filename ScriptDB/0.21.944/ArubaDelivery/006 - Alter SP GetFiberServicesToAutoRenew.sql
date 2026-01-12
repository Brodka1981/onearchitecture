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
        FiberServices.Duration AS AutoRenewFrequencyDuration,
        FiberServices.PendingRenewOrderId,
        Services.CustomerID,
        Services.LoginID,
        Services.Login
    FROM FiberServices
    JOIN Services ON Services.ServiceID = FiberServices.ServiceID
    WHERE Services.ActivatedOnUtc IS NOT NULL
        AND CAST(Services.ExpiresOnUtc AS DATE) <= CAST(DATEADD(d, @DayBeforeExpire, GETDATE()) AS DATE) -- GETDATE is not a mistake here
		-- column ExpiresOnUtc contains only the day part (without time) which is the exact day on which service expires 
		-- (it's not an UTC time date, so no need to use GETUTCDATE for comparison)
        AND FiberServices.ConnectivityServiceStatusId <> 7 -- Deactivated
 
END