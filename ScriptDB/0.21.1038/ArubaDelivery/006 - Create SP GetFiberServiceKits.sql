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
	@Pop VARCHAR(100)
)
AS
BEGIN

	SELECT
		Kit,
		Port
	FROM FiberServiceKits
	WHERE Pop = @Pop

END