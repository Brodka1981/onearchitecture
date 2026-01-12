USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceAvailablePops')
    DROP PROCEDURE [dbo].[GetFiberServiceAvailablePops]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceAvailablePops]
AS
BEGIN  
    SELECT Pop
    FROM [dbo].[FiberServiceSvlans]
    WHERE IsActive = 1    
END