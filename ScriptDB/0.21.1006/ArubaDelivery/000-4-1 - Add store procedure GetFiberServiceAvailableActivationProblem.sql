USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetFiberServiceAvailablePops]    Script Date: 24/11/2021 12:10:21 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF (
EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceAvailableActivationProblem')
OR
EXISTS (SELECT 1 FROM sys.procedures WHERE [name] = 'GetFiberServiceAvailableActivationProblem')
)
    DROP PROCEDURE [dbo].[GetFiberServiceAvailableActivationProblem]
GO


CREATE PROCEDURE [dbo].[GetFiberServiceAvailableActivationProblem]
AS
BEGIN  
    SELECT FiberServiceActivationProblemId, Name, IsActive
    FROM [dbo].[FiberServiceActivationProblem]
	WHERE IsActive = 1
END
GO


