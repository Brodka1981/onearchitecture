USE ArubaDelivery

IF NOT EXISTS (
  SELECT * 
  FROM   sys.columns 
  WHERE  object_id = OBJECT_ID(N'[dbo].[FiberServiceComplianceCommunications]') 
         AND name = 'FiberServiceComplianceCommunicationTypeId'
)
BEGIN 
 
 ALTER TABLE FiberServiceComplianceCommunications ADD FiberServiceComplianceCommunicationTypeId INT

END
