USE [ArubaDelivery]
GO

IF EXISTS (
        SELECT type_desc, type
        FROM sys.procedures WITH(NOLOCK)
        WHERE NAME = 'DeleteFiberServiceActivationProblems'
            AND type = 'P'
      )
     DROP PROCEDURE dbo.DeleteFiberServiceActivationProblems
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[DeleteFiberServiceActivationProblems]
(	
	@FiberServiceId INT
)
AS
BEGIN
        DELETE FROM FiberServiceActivationProblem
        WHERE FiberServiceId = @FiberServiceId
END
GO