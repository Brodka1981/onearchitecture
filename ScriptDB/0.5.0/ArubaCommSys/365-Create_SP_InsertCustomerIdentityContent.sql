SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertCustomerIdentityContent')
    DROP PROCEDURE dbo.[InsertCustomerIdentityContent]
GO



CREATE PROCEDURE [dbo].[InsertCustomerIdentityContent]
	@CustomerCode varchar(64),
	@IdentityTypeId int,
	@CustomerTypeId int, 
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
	@CreatedBy varchar(64),
	@ModifiedBy varchar(64),
	@CustomerIdentityId int output
	
AS
BEGIN
	SET NOCOUNT ON
	
	declare @IdentityInstanceNumber as int
	
	IF @IdentityTypeId in (1,2) 
	BEGIN
	    set @IdentityInstanceNumber = 0;
	END
	ELSE
	BEGIN
	    select @IdentityInstanceNumber=isnull(MAX(IdentityInstanceNumber),0)+1
	      from [dbo].[CUST_SubjectIdentities] with(serializable, updlock)
		  inner join CUST_Subjects s on s.SubjectId=CUST_SubjectIdentities.SubjectId
	     where s.[SubjectCode]=@CustomerCode
	       and [SubjectIdentityTypeId]=@IdentityTypeId
	END
	

	INSERT INTO [dbo].[CUST_SubjectIdentities]
           ([SubjectId]					
           ,[SubjectIdentityTypeId]
           ,[SubjectIdentityLegalTypeId] 
           ,[IdentityInstanceNumber]
           ,[FirstName]
           ,[LastName]
           ,[BusinessName]
           ,[BirthDate]
           ,[Gender]
           ,[FiscalCode]
           ,[VatNumber1]
           ,[VatNumber2]
           ,[Nationality]
           ,[CountryID]
           ,[CityID]
           ,[City]
           ,[Province]
           ,[StreetAddress]
           ,[StreetNumber]
           ,[ZipCode]
           ,[BirthCountryID]
           ,[BirthCityID]
           ,[BirthCity]
           ,[BirthProvince]
           ,[DocValidityFromDate]
           ,[DocValidityToDate]
           ,[DocCertAuthority]
           ,[DocTypeId]
           ,[DocNumberCode]
           ,[PhoneNumber]
           ,[MobilePhoneNumber]
           ,[FaxNumber]
           ,[Email]
           ,[SecondaryEmail]
           ,[CertifiedEmail]
           ,[Skype]
           ,[Facebook]
           ,[Twitter]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy])
     VALUES
           ((select SubjectId from CUST_Subjects where SubjectTypeId=4 and SubjectCode=@CustomerCode), 
           @IdentityTypeId, 
           @CustomerTypeId,
           @IdentityInstanceNumber,
           @FirstName, 
           @LastName, 
           @BusinessName, 
           @BirthDate, 
           @Gender, 
           @FiscalCode,
           @VatNumber1,
           @VatNumber2,
           @Nationality,
           (SELECT MAX(CountryID)  FROM [CUST_Countries] WHERE IsoCode = @CountryCode), 
           (SELECT MAX(CityID)  FROM [CUST_Cities] WHERE Code = @CityCode),
           @City, 
           @Province, 
           @StreetAddress,
           @StreetNumber,
           @ZipCode, 
           (SELECT MAX(CountryID)  FROM [CUST_Countries] WHERE IsoCode = @BirthCountryCode), 
           (SELECT MAX(CityID)  FROM [CUST_Cities] WHERE Code = @BirthCityCode),
           @BirthCity, 
           @BirthProvince, 
           @DocValidityFromDate, 
           @DocValidityToDate, 
           @DocCertAuthority,
           @DocTypeId, 
           @DocNumberCode,
           @PhoneNumber, 
           @MobilePhoneNumber,
           @FaxNumber, 
           @Email, 
           @SecondaryEmail, 
           @CertifiedEmail, 
           @Skype, 
           @Facebook, 
           @Twitter, 
           GETUTCDATE(), 
           @CreatedBy, 
           GETUTCDATE(),
           @ModifiedBy) 
           
           
     SELECT @CustomerIdentityId = SCOPE_IDENTITY()

END




GO
COMMIT
GO
