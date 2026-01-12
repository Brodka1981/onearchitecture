USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * 
  FROM sys.foreign_keys 
   WHERE object_id = OBJECT_ID(N'FK_FiberServiceComplianceCommunications_FiberServiceComplianceCommunicationTypes')
   AND parent_object_id = OBJECT_ID(N'dbo.FiberServiceComplianceCommunications')
)
BEGIN
    ALTER TABLE [dbo].[FiberServiceComplianceCommunications]  WITH CHECK ADD  CONSTRAINT [FK_FiberServiceComplianceCommunications_FiberServiceComplianceCommunicationTypes] FOREIGN KEY([FiberServiceComplianceCommunicationTypeId])
	REFERENCES [dbo].[FiberServiceComplianceCommunicationTypes] ([FiberServiceComplianceCommunicationTypeId])

	ALTER TABLE [dbo].[FiberServiceComplianceCommunications] CHECK CONSTRAINT [FK_FiberServiceComplianceCommunications_FiberServiceComplianceCommunicationTypes]
END