SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOrderIdentity')
    DROP PROCEDURE dbo.[GetOrderIdentity]
GO

CREATE PROCEDURE [dbo].[GetOrderIdentity]
	@IdentityTypeId int,
	@OrderCode varchar(64)
AS

BEGIN

	declare @OrderId int
	select @OrderId = OrderID from COMM_Orders where OrderCode = @OrderCode

	select  
		SUB.[SubjectIdentityID]
      ,SUB.[IdentityInstanceNumber]
      ,SUB.[SubjectId]
      ,SUB.[SubjectIdentityTypeId]
      ,SUB.[SubjectIdentityLegalTypeId]
      ,SUB.[FirstName]
      ,SUB.[LastName]
      ,SUB.[BusinessName]
      ,SUB.[BirthDate]
      ,SUB.[Gender]
      ,SUB.[FiscalCode]
      ,SUB.[VatNumber1]
      ,SUB.[VatNumber2]
      ,SUB.[Nationality]
      ,SUB.[CountryID]
      ,ResCountries.IsoCode as CountryCode
      ,SUB.[CityID]
      ,ResCities.Code as CityCode
      ,SUB.[City]
      ,SUB.[Province]
      ,ResProv.Code as ProvinceCode
      ,SUB.[StreetAddress]
      ,SUB.[StreetNumber]
      ,SUB.[ZipCode]
      ,SUB.[BirthCountryID]
	  ,BirthCountries.IsoCode as BirthCountryCode
      ,SUB.[BirthCityID]
      ,BirthCities.Code as BirthCityCode
      ,SUB.[BirthCity]
      ,SUB.[BirthProvince]
      ,BirthProv.Code as BirthProvinceCode
      ,SUB.[DocValidityFromDate]
      ,SUB.[DocValidityToDate]
      ,SUB.[DocCertAuthority]
      ,SUB.[DocTypeId]
      ,SUB.[DocNumberCode]
      ,SUB.[PhoneNumber]
      ,SUB.[MobilePhoneNumber]
      ,SUB.[FaxNumber]
      ,SUB.[Email]
      ,SUB.[SecondaryEmail]
      ,SUB.[CertifiedEmail]
      ,SUB.[Skype]
      ,SUB.[Facebook]
      ,SUB.[Twitter]

	from COMM_OrderCustomerIdentities as OC 
	inner join CUST_SubjectIdentities as SUB on oc.CustomerIdentityID = SUB.SubjectIdentityID
    left join [CUST_Cities] ResCities on ResCities.CityID=SUB.CityID 
    left join [CUST_Provinces] ResProv on ResProv.ProvinceID=ResCities.ProvinceID
    left join [CUST_Countries] ResCountries on ResCountries.CountryID=SUB.CountryID 
    left join [CUST_Cities] BirthCities on BirthCities.CityID=SUB.BirthCityID
    left join [CUST_Provinces] BirthProv on BirthProv.ProvinceID=BirthCities.ProvinceID
    left join [CUST_Countries] BirthCountries on BirthCountries.CountryID=SUB.BirthCountryID
	where sub.SubjectIdentityTypeId = @IdentityTypeId And OrderID = @OrderId

END



GO
COMMIT
GO
