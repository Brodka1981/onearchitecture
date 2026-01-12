USE [ArubaDelivery]
GO

IF EXISTS (SELECT * 
  FROM sys.foreign_keys 
   WHERE object_id = OBJECT_ID(N'FK_FiberServiceComplianceCommunications_FiberServiceComplianceCommunicationTypes')
   AND parent_object_id = OBJECT_ID(N'dbo.FiberServiceComplianceCommunications')
)
BEGIN

	ALTER TABLE [dbo].[FiberServiceComplianceCommunications]
	DROP CONSTRAINT [FK_FiberServiceComplianceCommunications_FiberServiceComplianceCommunicationTypes];

END