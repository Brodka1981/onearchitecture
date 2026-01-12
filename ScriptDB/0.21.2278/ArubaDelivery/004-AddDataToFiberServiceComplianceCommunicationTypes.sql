USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 
  FROM FiberServiceComplianceCommunicationTypes 
   WHERE FiberServiceComplianceCommunicationTypeId = 1 AND [Name] = 'EconomicAgreementCommunication'
)
BEGIN
INSERT INTO [dbo].[FiberServiceComplianceCommunicationTypes]
           ([FiberServiceComplianceCommunicationTypeId]
           ,[Name]
           ,[Description])
     VALUES
           (1
           ,'EconomicAgreementCommunication'
           ,'Comunicazione delle condizioni economiche sottoscritte')
		   
END

IF NOT EXISTS (SELECT 1 
  FROM FiberServiceComplianceCommunicationTypes 
   WHERE FiberServiceComplianceCommunicationTypeId = 2 AND [Name] = 'AnnualContractCommunication'
)
BEGIN
INSERT INTO [dbo].[FiberServiceComplianceCommunicationTypes]
           ([FiberServiceComplianceCommunicationTypeId]
           ,[Name]
           ,[Description])
     VALUES
           (2
           ,'AnnualContractCommunication'
           ,'Comunicazione annuale per linee con contratto superiore a 12 mesi')
		   
END