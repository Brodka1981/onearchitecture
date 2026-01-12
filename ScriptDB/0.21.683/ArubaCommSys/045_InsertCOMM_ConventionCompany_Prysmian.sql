USE [ArubaCommSys]
GO

BEGIN TRAN

DECLARE 
@_ConventionID INT = NULL,
@_ConventionCompanyID INT = NULL, 
@_ConventionPayerTypeID INT = NULL,
@_BusinessName NVARCHAR(100) = 'Prysmian S.p.A.' , 
@_ConventionCode NVARCHAR(30) = 'PRYSMIAN20';

SELECT @_ConventionID = [ConventionID]
FROM [ArubaCommSys].[dbo].[COMM_Conventions]
WHERE [ConventionCode] = @_ConventionCode

SELECT @_ConventionPayerTypeID = [ConventionPayerTypeID]
FROM [ArubaCommSys].[dbo].[COMM_ConventionPayerTypes]
WHERE [Name] = 'Company'

SELECT @_ConventionCompanyID = [ConventionCompanyID]
FROM [ArubaCommSys].[dbo].[COMM_ConventionCompany]
WHERE [BusinessName] = @_BusinessName

IF (@_ConventionCompanyID IS NULL OR @_ConventionPayerTypeID <= 0)	
	BEGIN

		INSERT INTO [ArubaCommSys].[dbo].[COMM_ConventionCompany] (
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
			[CustomerTypeID] )
		VALUES  (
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
			3 )

		SET @_ConventionCompanyID = @@IDENTITY

		INSERT INTO [ArubaCommSys].[dbo].[COMM_ConventionsCompanies]
			( [ConventionID], [ConventionCompanyID], [ConventionPayerTypeID] )
		VALUES
			( @_ConventionID, @_ConventionCompanyID, @_ConventionPayerTypeID );
		
	END
	ELSE
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_ConventionCompany]
		SET  [BusinessName] = @_BusinessName,
			[Address] = '	Via Chiese 6',
			[PostalCode] = '20126',
			[City] = 'Milano',
			[Province]='MI',
			[State]='IT',
			[Phone]=NULL,
			[Email]='cybersecurity@pec.prysmian.com',
			[EmailPec] ='invoice.it1170@prysmiangroup.com',
			[FiscalCode] =NULL,
			[VATNumber]='04866320965',
			[CustomerTypeID] = 3
		WHERE ConventionCompanyID = @_ConventionCompanyID;
	END
GO

COMMIT TRAN