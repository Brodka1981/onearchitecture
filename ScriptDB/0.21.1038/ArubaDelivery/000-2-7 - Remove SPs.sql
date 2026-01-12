USE [ArubaDelivery]
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceAvailablePops')
    DROP PROCEDURE [dbo].[GetFiberServiceAvailablePops]
GO