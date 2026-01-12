USE [ArubaCommSys]
GO

IF NOT EXISTS (SELECT * FROM COMM_CompanyPaymentTypes WHERE PaymentTypeSubCode = 'INGENICO')
BEGIN
	INSERT INTO COMM_CompanyPaymentTypes
	   (CompanyPaymentTypeID
	   ,CompanyID
	   ,PaymentTypeID
	   ,IsEnabled
	   ,IsPublic
	   ,PaymentCoordinates
	   ,IsTokenized
	   ,PaymentTypeSubCode
	   ,RelativeIndex)
	VALUES
	   ((SELECT MAX(CompanyPaymentTypeID) + 1 FROM COMM_CompanyPaymentTypes)
	   ,1
	   ,(SELECT PaymentTypeID FROM COMM_PaymentTypes WHERE PaymentTypeCode = 'Ingenico')
	   ,0
	   ,1
	   ,NULL
	   ,1
	   ,'INGENICO'
	   ,5)
END
GO


