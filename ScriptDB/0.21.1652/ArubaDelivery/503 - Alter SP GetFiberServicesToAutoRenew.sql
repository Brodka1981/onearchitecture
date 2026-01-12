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
        FS.ServiceId,
        CAST(S.ExpiresOnUtc AS DATE) AS [ExpireDate],
        FS.Duration AS AutoRenewFrequencyDuration,
        FS.PendingRenewOrderId,
        S.CustomerID,
        S.LoginID,
        S.[Login]
    FROM FiberServices FS
    JOIN [Services] S ON S.ServiceID = FS.ServiceID
    JOIN FiberServiceOrderCustomerTypes OCT ON OCT.FiberServiceOrderCustomerTypeId = FS.FiberServiceOrderCustomerTypeId
    WHERE S.ActivatedOnUtc IS NOT NULL
        AND CAST(S.ExpiresOnUtc AS DATE) <= CAST(DATEADD(d, @DayBeforeExpire, GETDATE()) AS DATE) -- GETDATE is not a mistake here
		-- column ExpiresOnUtc contains only the day part (without time) which is the exact day on which service expires 
		-- (it's not an UTC time date, so no need to use GETUTCDATE for comparison)
        AND FS.ConnectivityServiceStatusId <> 7 -- Deactivated
        AND OCT.[Name] <> 'PianetaFibra'
 
END