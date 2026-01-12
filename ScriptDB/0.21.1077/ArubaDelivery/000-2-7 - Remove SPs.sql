USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceOrderAdditionalInfo')
    DROP PROCEDURE [dbo].[GetFiberServiceOrderAdditionalInfo]
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateFiberServiceOrderAdditionalInfo')
    DROP PROCEDURE [dbo].[UpdateFiberServiceOrderAdditionalInfo]
GO