SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaMessageBroker]
GO

DELETE
  FROM [ArubaMessageBroker].[dbo].[MapperWebApiWorkflow]
  WHERE [Controller] = 'UserDevices'
    AND [Action] IN ('SaveUserDevice', 'DisconnectUserDevice', 'DisconnectDevice', 'RenewDeviceID')
    AND [CompanyID] = 1

COMMIT
GO