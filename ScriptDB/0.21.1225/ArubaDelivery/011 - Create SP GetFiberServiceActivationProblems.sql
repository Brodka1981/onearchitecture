USE [ArubaDelivery]
GO

IF EXISTS (
        SELECT type_desc, type
        FROM sys.procedures WITH(NOLOCK)
        WHERE NAME = 'GetFiberServiceActivationProblems'
            AND type = 'P'
      )
     DROP PROCEDURE dbo.GetFiberServiceActivationProblems
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[GetFiberServiceActivationProblems]
(	
	@FiberServiceId INT
)
AS
BEGIN
        SELECT FiberServiceActivationProblemTypeId FROM FiberServiceActivationProblem
        WHERE FiberServiceId = @FiberServiceId
END
GO