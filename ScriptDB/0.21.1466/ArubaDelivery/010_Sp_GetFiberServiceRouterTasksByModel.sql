USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceRouterTasksByModel')
    DROP PROCEDURE [dbo].[GetFiberServiceRouterTasksByModel]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceRouterTasksByModel]
(
    @Vendor VARCHAR(50),
    @Model VARCHAR(50)
)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT DISTINCT
        FSRT.FiberServiceRouterTaskCode
       
    FROM FiberServiceRouterTasks FSRT

    WHERE FSRT.FiberServiceRouterVendor = @Vendor 
        AND (FSRT.FiberServiceRouterModel = @Model OR FSRT.FiberServiceRouterModel = '*')

END
GO
