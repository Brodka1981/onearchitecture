 USE [ArubaConfig]
BEGIN TRANSACTION;
GO
BEGIN
  update [ArubaConfig].[dbo].[SSODestinationServices]
  set DestinationUrl='https://%host%/API/v1.0/REST/login'
  where ServiceName='smsPanel'
  END
  GO

COMMIT TRANSACTION;
