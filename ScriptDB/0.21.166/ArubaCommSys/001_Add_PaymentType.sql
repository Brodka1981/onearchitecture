USE [ArubaCommSys]
GO

IF NOT EXISTS (SELECT * FROM COMM_PaymentTypes WHERE PaymentTypeCode = 'Ingenico')
BEGIN
	INSERT INTO COMM_PaymentTypes
	   (PaymentTypeID
	   ,PaymentTypeCode
	   ,Description
	   ,RequiresRedirect
	   ,IsSynchronous)
	VALUES
	   ((SELECT MAX(PaymentTypeID) + 1 FROM COMM_PaymentTypes)
	   ,'Ingenico'
	   ,'Ingenico'
	   ,1
	   ,1)
END
GO