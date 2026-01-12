USE [ArubaDelivery]
GO

IF NOT EXISTS (
  SELECT * 
  FROM   sys.columns 
  WHERE  object_id = OBJECT_ID(N'[dbo].[FiberServices]') 
         AND name = 'FiberServiceActivationProblemId'
)
BEGIN

ALTER TABLE [dbo].[FiberServices]
 ADD FiberServiceActivationProblemId INT NULL;

END
GO

IF NOT EXISTS (
  SELECT * 
  FROM  [dbo].[FiberServiceActivationProblem]
)
BEGIN

INSERT INTO [dbo].[FiberServiceActivationProblem] ( FiberServiceId, FiberServiceActivationProblemTypeId)
	SELECT  ServiceId, FiberServiceActivationProblemId
	FROM    FiberServices
	WHERE FiberServiceActivationProblemId IS NOT NULL
END
GO