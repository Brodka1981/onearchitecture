USE ArubaMessageBroker
GO

UPDATE Scheduler set enabled=0  
where name = 'SMS_SET_CLEAR_EXPIRED_CREDIT'
GO 