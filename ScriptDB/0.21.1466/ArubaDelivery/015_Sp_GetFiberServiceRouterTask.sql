SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceRouterTask')
    DROP PROCEDURE [dbo].[GetFiberServiceRouterTask]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceRouterTask]
(
    @TaskCode VARCHAR(50),
    @Vendor VARCHAR(50),
    @Model VARCHAR(50)
)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT TOP 1
        FSRT.FiberServiceRouterTaskCode,
        FSRT.FiberServiceRouterVendor,
        FSRT.FiberServiceRouterModel,
        FSRT.AcsTemplateName,
        FSRT.AcsTaskName
       
    FROM FiberServiceRouterTasks FSRT

    WHERE FSRT.FiberServiceRouterTaskCode = @TaskCode
        AND FSRT.FiberServiceRouterVendor = @Vendor 
        AND (FSRT.FiberServiceRouterModel = @Model OR FSRT.FiberServiceRouterModel = '*')

    ORDER BY
        CASE
            WHEN FSRT.FiberServiceRouterModel <> '*' THEN 1 ELSE 2
        END ASC

END
GO
