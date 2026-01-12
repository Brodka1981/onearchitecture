/****** Script for SelectTopNRows command from SSMS  ******/
USE ArubaMessageBroker
 GO
 
UPDATE [ArubaMessageBroker].[dbo].[Scheduler]
 SET [Enabled] = 1
 WHERE Name = 'CONNECTIVITY_ORDER_CANCELLATION_DOCUMENT_NOT_UPLOADED'