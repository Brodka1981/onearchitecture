--BEGIN

/*
SET IDENTITY_INSERT COMM_CompanyPaymentConditions ON

--COMM_CompanyPaymentConditions
--9Net
IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentConditions WHERE CompanyPaymentConditionID = 1)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentConditions]([CompanyPaymentConditionID],[CompanyID],[CompanyPaymentConditionCode],[Description],[RelativeIndex],[IsDefault],[IsDelayedPayment]) VALUES (1, 4, '8', 'RIMESSA DIRETTA', 0, 1, 0)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentConditions WHERE CompanyPaymentConditionID = 2)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentConditions]([CompanyPaymentConditionID],[CompanyID],[CompanyPaymentConditionCode],[Description],[RelativeIndex],[IsDefault],[IsDelayedPayment]) VALUES (2, 4, '11', 'BONIFICO EFFETTUATO', 1, 0, 0)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentConditions WHERE CompanyPaymentConditionID = 3)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentConditions]([CompanyPaymentConditionID],[CompanyID],[CompanyPaymentConditionCode],[Description],[RelativeIndex],[IsDefault],[IsDelayedPayment]) VALUES (3, 4, '6', 'CARTA DI CREDITO', 2, 0, 0)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentConditions WHERE CompanyPaymentConditionID = 4)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentConditions]([CompanyPaymentConditionID],[CompanyID],[CompanyPaymentConditionCode],[Description],[RelativeIndex],[IsDefault],[IsDelayedPayment]) VALUES (4, 4, '12', 'C/C POSTALE', 4, 0, 0)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentConditions WHERE CompanyPaymentConditionID = 5)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentConditions]([CompanyPaymentConditionID],[CompanyID],[CompanyPaymentConditionCode],[Description],[RelativeIndex],[IsDefault],[IsDelayedPayment]) VALUES (5, 4, '3', 'RIBA 30 GG FM', 5, 0, 1)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentConditions WHERE CompanyPaymentConditionID = 6)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentConditions]([CompanyPaymentConditionID],[CompanyID],[CompanyPaymentConditionCode],[Description],[RelativeIndex],[IsDefault],[IsDelayedPayment]) VALUES (6, 4, 'PAY', 'PAYPAL', 6, 0, 0)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentConditions WHERE CompanyPaymentConditionID = 7)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentConditions]([CompanyPaymentConditionID],[CompanyID],[CompanyPaymentConditionCode],[Description],[RelativeIndex],[IsDefault],[IsDelayedPayment]) VALUES (7, 4, '1', 'CASSA CONTANTI', 7, 0, 0)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentConditions WHERE CompanyPaymentConditionID = 8)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentConditions]([CompanyPaymentConditionID],[CompanyID],[CompanyPaymentConditionCode],[Description],[RelativeIndex],[IsDefault],[IsDelayedPayment]) VALUES (8, 4, '13', 'OMAGGIO', 8, 0, 0)

--ARUBA
IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentConditions WHERE CompanyPaymentConditionID = 9)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentConditions]([CompanyPaymentConditionID],[CompanyID],[CompanyPaymentConditionCode],[Description],[RelativeIndex],[IsDefault],[IsDelayedPayment]) VALUES (9,1,'a','test a', 1,0,0)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentConditions WHERE CompanyPaymentConditionID = 10)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentConditions]([CompanyPaymentConditionID],[CompanyID],[CompanyPaymentConditionCode],[Description],[RelativeIndex],[IsDefault],[IsDelayedPayment]) VALUES (10,1,'b','test b', null,1,0)

IF NOT EXISTS(SELECT * FROM [dbo].COMM_CompanyPaymentConditions WHERE CompanyPaymentConditionID = 11)
INSERT INTO [ArubaCommSys].[dbo].[COMM_CompanyPaymentConditions]([CompanyPaymentConditionID],[CompanyID],[CompanyPaymentConditionCode],[Description],[RelativeIndex],[IsDefault],[IsDelayedPayment]) VALUES (11,1,'c','test c', null,0,0)

--END
SET IDENTITY_INSERT COMM_CompanyPaymentConditions OFF
*/