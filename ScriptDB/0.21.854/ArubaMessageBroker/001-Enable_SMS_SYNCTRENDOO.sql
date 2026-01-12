USE [ArubaMessageBroker]


UPDATE [ArubaMessageBroker].[dbo].[Scheduler]
  SET Enabled = 1
  Where Name = 'SMS_SYNCTRENDOO'