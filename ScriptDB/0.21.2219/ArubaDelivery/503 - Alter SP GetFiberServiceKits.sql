USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceKits')
    DROP PROCEDURE [dbo].[GetFiberServiceKits]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceKits]
(
    @Kit VARCHAR(100) = NULL
)
AS
BEGIN

    SELECT
        Kit,
        PrimaryNasIdentifier,
        SecondaryNasIdentifier,
        UserPort,
        ProvisioningPort,
        IsPacPalEnabled
    FROM FiberServiceKitParameters
    WHERE (@Kit IS NULL OR Kit = @Kit)

END
