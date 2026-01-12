USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceKitPops')
    DROP PROCEDURE [dbo].[GetFiberServiceKitPops]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceKitPops]
(
    @Pop VARCHAR(100) = NULL
)
AS
BEGIN

    SELECT
        K.Kit,
        K.Pop,
        KP.ProvisioningPort
    FROM FiberServiceKits K
    JOIN FiberServiceKitParameters KP ON KP.Kit = K.Kit
    WHERE (@Pop IS NULL OR K.Pop = @Pop)

END
