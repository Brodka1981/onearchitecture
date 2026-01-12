
IF NOT EXISTS(SELECT * FROM [dbo].COMM_PaymentTypes WHERE [PaymentTypeID] = 1)
INSERT INTO [dbo].[COMM_PaymentTypes]([PaymentTypeID],[PaymentTypeCode],[Description],[RequiresRedirect],[IsSynchronous])VALUES(1,'CreditCard','Credit card',1,1)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_PaymentTypes WHERE [PaymentTypeID] = 3)
INSERT INTO [dbo].[COMM_PaymentTypes]([PaymentTypeID],[PaymentTypeCode],[Description],[RequiresRedirect],[IsSynchronous])VALUES(3,'PayPal','PayPal',1,1)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_PaymentTypes WHERE [PaymentTypeID] = 4)
INSERT INTO [dbo].[COMM_PaymentTypes]([PaymentTypeID],[PaymentTypeCode],[Description],[RequiresRedirect],[IsSynchronous])VALUES(4,'WireTransfer','Wire transfer',0,0)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_PaymentTypes WHERE [PaymentTypeID] = 5)
INSERT INTO [dbo].[COMM_PaymentTypes]([PaymentTypeID],[PaymentTypeCode],[Description],[RequiresRedirect],[IsSynchronous])VALUES(5,'NonPrecompiledPaymentSlip','Non-precompiled Payment Slip',0,0)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_PaymentTypes WHERE [PaymentTypeID] = 6)
INSERT INTO [dbo].[COMM_PaymentTypes]([PaymentTypeID],[PaymentTypeCode],[Description],[RequiresRedirect],[IsSynchronous])VALUES(6,'PrecompiledPaymentSlip','Precompiled Payment Slip',0,0)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_PaymentTypes WHERE [PaymentTypeID] = 7)
INSERT INTO [dbo].[COMM_PaymentTypes]([PaymentTypeID],[PaymentTypeCode],[Description],[RequiresRedirect],[IsSynchronous])VALUES(7,'CheckPayment','Check Payment',0,0)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_PaymentTypes WHERE [PaymentTypeID] = 8)
INSERT INTO [dbo].[COMM_PaymentTypes]([PaymentTypeID],[PaymentTypeCode],[Description],[RequiresRedirect],[IsSynchronous])VALUES(8,'CashPayment','Cash Payment',0,0)

--COMM_CompanyPaymentTypes
--9Net

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentTypes WHERE CompanyPaymentTypeID = 7)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentTypes]([CompanyPaymentTypeID],[CompanyID],[PaymentTypeID],[PaymentTypeSubCode],[IsEnabled],[IsPublic],[IsTokenized],[PaymentCoordinates],[RelativeIndex]) VALUES (7,4,7,'ASSGN',1,0,0,Null,Null)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentTypes WHERE CompanyPaymentTypeID = 8)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentTypes]([CompanyPaymentTypeID],[CompanyID],[PaymentTypeID],[PaymentTypeSubCode],[IsEnabled],[IsPublic],[IsTokenized],[PaymentCoordinates],[RelativeIndex]) VALUES (8,4,4,'CCINT',1,1,0,Null,Null)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentTypes WHERE CompanyPaymentTypeID = 9)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentTypes]([CompanyPaymentTypeID],[CompanyID],[PaymentTypeID],[PaymentTypeSubCode],[IsEnabled],[IsPublic],[IsTokenized],[PaymentCoordinates],[RelativeIndex]) VALUES (9,4,8,'CCONT',1,0,0,Null,Null)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentTypes WHERE CompanyPaymentTypeID = 10)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentTypes]([CompanyPaymentTypeID],[CompanyID],[PaymentTypeID],[PaymentTypeSubCode],[IsEnabled],[IsPublic],[IsTokenized],[PaymentCoordinates],[RelativeIndex]) VALUES (10,4,5,'CCPOS',1,1,0,Null,Null)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentTypes WHERE CompanyPaymentTypeID = 11)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentTypes]([CompanyPaymentTypeID],[CompanyID],[PaymentTypeID],[PaymentTypeSubCode],[IsEnabled],[IsPublic],[IsTokenized],[PaymentCoordinates],[RelativeIndex]) VALUES (11,4,4,'CCRBCC',1,0,0,Null,Null)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentTypes WHERE CompanyPaymentTypeID = 12)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentTypes]([CompanyPaymentTypeID],[CompanyID],[PaymentTypeID],[PaymentTypeSubCode],[IsEnabled],[IsPublic],[IsTokenized],[PaymentCoordinates],[RelativeIndex]) VALUES (12,4,1,'CCRED',1,1,0,Null,1)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentTypes WHERE CompanyPaymentTypeID = 13)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentTypes]([CompanyPaymentTypeID],[CompanyID],[PaymentTypeID],[PaymentTypeSubCode],[IsEnabled],[IsPublic],[IsTokenized],[PaymentCoordinates],[RelativeIndex]) VALUES (13,4,3,'PAYP',1,1,0,Null,1)