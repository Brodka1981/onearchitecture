SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateCustomerIdentityContent')
    DROP PROCEDURE dbo.[UpdateCustomerIdentityContent]
GO



CREATE PROCEDURE [dbo].[UpdateCustomerIdentityContent]
	@CustomerCode varchar(64),
	@Nationality int,
	@CountryCode varchar(4),
	@CityCode nvarchar(64),
	@City nvarchar(50),
	@Province nvarchar(10),
	@StreetAddress nvarchar(100),
	@StreetNumber int,
	@ZipCode nvarchar(20),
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
   SET [Nationality] = @Nationality,
		CountryId = (select max(CountryId) from [CUST_Countries] where IsoCode = @CountryCode)
      ,[CityID] = (SELECT MAX(CityID)  FROM [CUST_Cities] WHERE Code = @CityCode)
      ,[City] = @City
      ,[Province] = @Province
      ,[StreetAddress] = @StreetAddress
      ,[StreetNumber] = @StreetNumber
      ,[ZipCode] = @ZipCode
      ,[DocValidityFromDate] = @DocValidityFromDate
      ,[DocValidityToDate] = @DocValidityToDate
      ,[DocCertAuthority] = @DocCertAuthority
      ,[DocTypeId] = @DocTypeId
      ,[DocNumberCode] = @DocNumberCode
      ,[PhoneNumber] = @PhoneNumber
      ,[MobilePhoneNumber] = @MobilePhoneNumber
      ,[FaxNumber] = @FaxNumber
      ,[Email] = @Email
      ,[SecondaryEmail] = @SecondaryEmail
      ,[CertifiedEmail] = @CertifiedEmail
      ,[Skype] = @Skype
      ,[Facebook] = @Facebook
      ,[Twitter] = @Twitter
      ,[ModifyOnUtc] = GETUTCDATE()
      ,[ModifiedBy] = @ModifiedBy
	  from [CUST_SubjectIdentities] inner join CUST_Subjects s on s.SubjectId = [CUST_SubjectIdentities].[SubjectId]
 WHERE SubjectCode = @CustomerCode and [SubjectIdentityTypeId] = 1
END




GO
COMMIT
GO
