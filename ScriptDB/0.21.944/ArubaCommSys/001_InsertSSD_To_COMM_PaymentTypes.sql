USE [ArubaCommSys]
GO
 IF NOT EXISTS (SELECT
		*
	FROM [dbo].[COMM_PaymentTypes]
	WHERE PaymentTypeCode = 'SDD' )
BEGIN
INSERT INTO [dbo].[COMM_PaymentTypes] ([PaymentTypeID]
,[PaymentTypeCode]
, [Description]
, [RequiresRedirect]
, [IsSynchronous])
	VALUES (10 , 'SDD', 'Sepa Direct Debit', 0, 0)
END
GO


