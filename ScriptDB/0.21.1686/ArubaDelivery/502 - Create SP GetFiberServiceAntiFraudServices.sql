USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceAntiFraudServices')
    DROP PROCEDURE [dbo].[GetFiberServiceAntiFraudServices]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceAntiFraudServices]
(
    @CustomerId INT
)
AS
BEGIN

    SELECT
        FS.DeactivationRequestedOnUtc,
        FS.ActivationBuildingId,
        FS.ActivationEgonAddressNumberId,
        CT.FiberServiceProviderId AS ProviderId
    FROM FiberServices FS
    JOIN [Services] S ON S.ServiceID = FS.ServiceId
    JOIN FiberServiceConnectionTypes CT ON CT.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId
    WHERE S.CustomerID = @CustomerId

END