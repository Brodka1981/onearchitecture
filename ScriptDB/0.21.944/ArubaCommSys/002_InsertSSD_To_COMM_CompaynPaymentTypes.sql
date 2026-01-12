USE [ArubaCommSys]
GO
 IF NOT EXISTS (SELECT
		*
	FROM [dbo].[COMM_CompanyPaymentTypes]
	WHERE PaymentTypeSubCode = 'SDD' )
BEGIN
INSERT INTO [dbo].[COMM_CompanyPaymentTypes] (CompanyPaymentTypeID 
, [CompanyID]
, [PaymentTypeID]
, [IsEnabled]
, [IsPublic]
, [PaymentCoordinates]
, [IsTokenized]
, [PaymentTypeSubCode]
, [RelativeIndex])
	VALUES (20
	, 1 
	, (SELECT PaymentTypeID FROM [dbo].[COMM_PaymentTypes] WHERE PaymentTypeCode = 'SDD')
	, 2
	, 1
	, NULL
	, 0
	, 'SDD'
	, 6)
END
GO


