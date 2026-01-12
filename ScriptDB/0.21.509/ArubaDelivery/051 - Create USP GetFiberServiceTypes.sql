USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceTypes')
	DROP PROCEDURE [dbo].[GetFiberServiceTypes]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceTypes]
(
    @Code NVARCHAR(50) = NULL
)
AS
BEGIN

    SELECT Id, Code, [Description]
    FROM FiberServiceTypes
    WHERE @Code IS NULL OR Code = @Code
    ORDER BY Code

END