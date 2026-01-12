USE [ArubaDelivery]
GO

IF EXISTS (
  SELECT * 
  FROM   sys.columns 
  WHERE  object_id = OBJECT_ID(N'[dbo].[FiberServices]') 
         AND name = 'FiberServiceActivationProblemId'
)
BEGIN

ALTER TABLE [dbo].[FiberServices]
DROP COLUMN FiberServiceActivationProblemId;

END