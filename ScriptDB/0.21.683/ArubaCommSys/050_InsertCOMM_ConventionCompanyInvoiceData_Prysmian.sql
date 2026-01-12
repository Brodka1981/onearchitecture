USE [ArubaCommSys]
GO

BEGIN TRAN

DECLARE 
@_BusinessName NVARCHAR(100) = 'Prysmian S.p.A.' , 
@_ConventionCompanyID INT = NULL, 
@_ConventionCompanyInvoiceDataID INT = NULL;

SELECT @_ConventionCompanyID = [ConventionCompanyID] 
  FROM [ArubaCommSys].[dbo].[COMM_ConventionCompany] 
 WHERE [BusinessName] = @_BusinessName

SELECT @_ConventionCompanyInvoiceDataID = [ConventionCompanyInvoiceDataID]
  FROM [ArubaCommSys].[dbo].[COMM_ConventionCompanyInvoiceData]
 WHERE [BusinessName] = @_BusinessName

IF ( @_ConventionCompanyID IS NOT NULL AND @_ConventionCompanyInvoiceDataID IS NULL)
BEGIN

	INSERT INTO [ArubaCommSys].[dbo].[COMM_ConventionCompanyInvoiceData] (
		[BusinessName],
		[Address],
		[PostalCode],
		[City],
		[Province],
		[State],
		[Phone],
		[Email],
		[EmailPec],
		[FiscalCode],
		[VATNumber],
		[SDICode],
		[FiscalTypeID],
		[ConventionCompanyID] )
	VALUES (
			@_BusinessName,
			'Via Chiese 6',
			'20126',
			'Milano',
			'MI',
			'IT',
			NULL,
			'cybersecurity@pec.prysmian.com',
			'invoice.it1170@prysmiangroup.com',
			NULL,
			'04866320965',
			'7WROYMY',
			3,
			@_ConventionCompanyID
)
END
ELSE
BEGIN
	UPDATE [ArubaCommSys].[dbo].[COMM_ConventionCompanyInvoiceData]
		SET [BusinessName] = @_BusinessName,
		[Address] = 'Via Chiese 6',
		[PostalCode] = '20126',
		[City] = 'Milano',
		[Province] = 'MI',
		[State] = 'IT',
		[Phone] = NULL,
		[Email] = 'cybersecurity@pec.prysmian.com',
		[EmailPec] = 'invoice.it1170@prysmiangroup.com',
		[FiscalCode] = NULL,
		[VATNumber] = '04866320965',
		[SDICode] = '7WROYMY',
		[FiscalTypeID] = 3,
		[ConventionCompanyID] = @_ConventionCompanyID	
	WHERE ConventionCompanyInvoiceDataID = @_ConventionCompanyInvoiceDataID;
END

COMMIT TRAN