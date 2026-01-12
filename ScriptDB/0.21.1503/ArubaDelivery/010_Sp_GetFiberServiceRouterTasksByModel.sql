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

    DECLARE @ModelLike VARCHAR(50);
	SELECT @ModelLike = CASE 
							WHEN CHARINDEX(' ', @Model) > 0 THEN SUBSTRING(@Model, 1, CHARINDEX(' ', @Model)-1)
							ELSE @Model
						END

	SELECT DISTINCT
        FSRT.FiberServiceRouterTaskCode
       
    FROM FiberServiceRouterTasks FSRT

    WHERE FSRT.FiberServiceRouterVendor = @Vendor 
        AND (FSRT.FiberServiceRouterModel  = @ModelLike OR FSRT.FiberServiceRouterModel = '*')

END
GO
