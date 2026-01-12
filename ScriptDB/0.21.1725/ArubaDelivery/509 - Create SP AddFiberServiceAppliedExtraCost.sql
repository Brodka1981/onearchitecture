USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberServiceAppliedExtraCost')
    DROP PROCEDURE [dbo].[AddFiberServiceAppliedExtraCost]
GO

CREATE PROCEDURE [dbo].[AddFiberServiceAppliedExtraCost]
(
    @ServiceId INT,
    @FiberServiceExtraCostTypeId INT,
    @AppliedDuration INT = NULL,
    @IsCurrent BIT = 1
)
AS
BEGIN
 
    INSERT INTO FiberServiceAppliedExtraCosts (
        FiberServiceId,
        FiberServiceExtraCostTypeId,
        AppliedDuration,
        IsCurrent
    )
    VALUES (
        @ServiceId,
        @FiberServiceExtraCostTypeId,
        @AppliedDuration,
        @IsCurrent
    )
 
END