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
    @AppliedDuration INT = NULL
)
AS
BEGIN
 
    UPDATE FiberServiceAppliedExtraCosts
    SET AppliedDuration = @AppliedDuration
    WHERE FiberServiceId = @ServiceId AND FiberServiceExtraCostTypeId = @FiberServiceExtraCostTypeId

	IF @@ROWCOUNT = 0
	BEGIN

		INSERT INTO FiberServiceAppliedExtraCosts (
			FiberServiceId,
			FiberServiceExtraCostTypeId,
			AppliedDuration
		)
		VALUES (
			@ServiceId,
			@FiberServiceExtraCostTypeId,
			@AppliedDuration
		)
		
	END
 
END