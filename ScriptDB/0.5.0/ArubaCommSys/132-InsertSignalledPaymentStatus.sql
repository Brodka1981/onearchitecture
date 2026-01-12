
IF NOT EXISTS(SELECT * FROM [dbo].COMM_SignalledPaymentStatus WHERE SignalledPaymentStatusID = 1)
INSERT INTO [dbo].COMM_SignalledPaymentStatus(SignalledPaymentStatusID,[Description])VALUES(1,'Signalled')
else
UPDATE [dbo].COMM_SignalledPaymentStatus set [Description] = 'Signalled' where SignalledPaymentStatusID = 1

IF NOT EXISTS(SELECT * FROM [dbo].COMM_SignalledPaymentStatus WHERE SignalledPaymentStatusID = 2)
INSERT INTO [dbo].COMM_SignalledPaymentStatus(SignalledPaymentStatusID,[Description])VALUES(2,'Confirmed')
else
UPDATE [dbo].COMM_SignalledPaymentStatus set [Description] = 'Confirmed' where SignalledPaymentStatusID = 2
