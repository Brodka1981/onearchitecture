SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaMessageBroker]
GO

DELETE
  FROM [ArubaMessageBroker].[dbo].[MapperWebApiWorkflow]
  WHERE [Controller] = 'Notifications'
    AND [Action] = 'SendNotification'
    AND [CompanyID] = 1

COMMIT
GO