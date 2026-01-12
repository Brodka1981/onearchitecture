USE [ArubaDelivery]
GO

IF EXISTS (
        SELECT type_desc, type
        FROM sys.procedures WITH(NOLOCK)
        WHERE NAME = 'GetFiberServiceActivationProblemTypes'
            AND type = 'P'
      )
     DROP PROCEDURE dbo.GetFiberServiceActivationProblemTypes
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[GetFiberServiceActivationProblemTypes]
AS
BEGIN
        SELECT FiberServiceActivationProblemTypeId, Name FROM FiberServiceActivationProblemTypes
END
GO