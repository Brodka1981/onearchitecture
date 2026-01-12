USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAppliedExtraCost')
    DROP PROCEDURE [dbo].[SetFiberServiceAppliedExtraCost]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAppliedExtraCost]
(
    @ServiceId INT,
    @FiberServiceExtraCostTypeId INT,
    @AppliedDuration INT = NULL,
    @IsCurrent BIT = 1
)
AS
BEGIN
 
    UPDATE FiberServiceAppliedExtraCosts
    SET AppliedDuration = @AppliedDuration,
        IsCurrent = @IsCurrent
    WHERE FiberServiceId = @ServiceId AND FiberServiceExtraCostTypeId = @FiberServiceExtraCostTypeId AND IsCurrent = 1
 
END