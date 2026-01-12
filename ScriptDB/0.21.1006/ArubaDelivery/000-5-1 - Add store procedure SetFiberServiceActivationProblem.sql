USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[SetFiberServiceActivated]    Script Date: 24/11/2021 12:25:24 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF (
EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceActivationProblem')
OR
EXISTS (SELECT 1 FROM sys.procedures WHERE [name] = 'SetFiberServiceActivationProblem')
)
    DROP PROCEDURE [dbo].[SetFiberServiceActivationProblem]
GO


CREATE PROCEDURE [dbo].[SetFiberServiceActivationProblem]
(	
	@ServiceId INT,
	@FiberServiceActivationProblemId INT
)
AS
BEGIN
        UPDATE FiberServices
        SET FiberServiceActivationProblemId = @FiberServiceActivationProblemId
        WHERE ServiceId = @ServiceId
END
GO


