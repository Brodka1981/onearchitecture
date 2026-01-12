USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServicePopsPassive')
    DROP PROCEDURE [dbo].[GetFiberServicePopsPassive]
GO

CREATE PROCEDURE [dbo].[GetFiberServicePopsPassive]
AS
BEGIN

    SELECT 
        Pop,
        ImportedOnUtc,
        ImportedFilename
    FROM FiberServicePopsPassive

END