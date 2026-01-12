SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateCustomerLegalRepresentative')
    DROP PROCEDURE dbo.[UpdateCustomerLegalRepresentative]
GO



CREATE PROCEDURE [dbo].[UpdateCustomerLegalRepresentative]
	@CustomerCode varchar(64),							
	@FirstName nvarchar(50),
	@LastName nvarchar(50),
	@BusinessName nvarchar(100),
	@BirthDate datetime,
	@Gender char(1),
	@FiscalCode nvarchar(50),
	@VatNumber1 nvarchar(50),
	@VatNumber2 nvarchar(50),
	@Nationality int,
	@CountryCode nvarchar(4),
	@CityCode nvarchar(64),
	@City nvarchar(50),
	@Province nvarchar(10),
	@StreetAddress nvarchar(100),
	@StreetNumber int,
	@ZipCode nvarchar(20),
	@BirthCountryCode nvarchar(4),
	@BirthCityCode nvarchar(64),
	@BirthCity nvarchar(50),
	@BirthProvince nvarchar(10),
	@DocValidityFromDate datetime,
	@DocValidityToDate datetime,
	@DocCertAuthority nvarchar(70),
	@DocTypeId int,
	@DocNumberCode nvarchar(50),
	@PhoneNumber nvarchar(20),
	@MobilePhoneNumber nvarchar(20),
	@FaxNumber nvarchar(20),
	@Email nvarchar(255),
	@SecondaryEmail nvarchar(255),
	@CertifiedEmail nvarchar(255),
	@Skype nvarchar(255),
	@Facebook nvarchar(255),
	@Twitter nvarchar(255),
	@ModifiedBy varchar(64)
	
AS
BEGIN
	SET NOCOUNT ON

	UPDATE [dbo].[CUST_SubjectIdentities]
		SET[FirstName]					=	@FirstName, 	
           [LastName]					=	@LastName, 
           [BusinessName]				=	@BusinessName, 
           [BirthDate]					=	@BirthDate, 
           [Gender]						=	@Gender, 
           [FiscalCode]					=	@FiscalCode,
           [VatNumber1]					=	@VatNumber1,
           [VatNumber2]					=	@VatNumber2,
           [Nationality]				=	@Nationality,
           [CountryID]					=	(SELECT MAX(CountryID)  FROM [CUST_Countries] WHERE IsoCode = @CountryCode), 
           [CityID]						=	(SELECT MAX(CityID)  FROM [CUST_Cities] WHERE Code = @CityCode),
           [City]						=	@City, 
           [Province]					=	@Province, 
           [StreetAddress]				=	@StreetAddress,
           [StreetNumber]				=	@StreetNumber,
           [ZipCode]					=	@ZipCode, 
           [BirthCountryID]				=	(SELECT MAX(CountryID)  FROM [CUST_Countries] WHERE IsoCode = @BirthCountryCode), 
           [BirthCityID]				=	(SELECT MAX(CityID)  FROM [CUST_Cities] WHERE Code = @BirthCityCode),
           [BirthCity]					=	@BirthCity, 
           [BirthProvince]				=	@BirthProvince, 
           [DocValidityFromDate]		=	@DocValidityFromDate, 
           [DocValidityToDate]			=	@DocValidityToDate, 
           [DocCertAuthority]			=	@DocCertAuthority,
           [DocTypeId]					=	@DocTypeId, 
           [DocNumberCode]				=	@DocNumberCode,
           [PhoneNumber]				=	@PhoneNumber, 
           [MobilePhoneNumber]			=	@MobilePhoneNumber,
           [FaxNumber]					=	@FaxNumber, 
           [Email]						=	@Email, 
           [SecondaryEmail]				=	@SecondaryEmail, 
           [CertifiedEmail]				=	@CertifiedEmail, 
           [Skype]						=	@Skype, 
           [Facebook]					=	@Facebook, 
           [Twitter]					=	@Twitter,  
           [ModifyOnUtc]				=	GETUTCDATE(),
           [ModifiedBy]					=	@ModifiedBy 

	from [CUST_SubjectIdentities] inner join CUST_Subjects s on s.SubjectId = [CUST_SubjectIdentities].[SubjectId]
		WHERE SubjectCode = @CustomerCode 
		and [SubjectIdentityTypeId] = 2

END




GO
COMMIT
GO
