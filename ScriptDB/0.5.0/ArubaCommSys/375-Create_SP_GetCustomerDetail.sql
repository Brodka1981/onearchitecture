SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCustomerDetail')
    DROP PROCEDURE dbo.[GetCustomerDetail]
GO



CREATE procedure [dbo].[GetCustomerDetail]
	@CustomerCode varchar(64),	
	@NotesVisible bit
as
Begin
	
    IF @CustomerCode is not null 
    BEGIN
	
		SELECT	Brands.BrandCode,
				Brands.Name BrandName, 
				Companies.SubjectCode CompanyCode, 
				Customers.SubjectCode, 
				Users.UserName User_Username,	
				Identities.SubjectIdentityTypeId Ide_IdentityTypeId, 
				Identities.IdentityInstanceNumber,
				Identities.SubjectIdentityLegalTypeId Ide_SubjectLegalType, 
				Identities.SubjectIdentityID Ide_IdentityID,
				Identities.Email Ide_Email,
				Identities.SecondaryEmail Ide_SecondaryEmail,
				Identities.Gender Ide_Gender,
			    Identities.FirstName Ide_FirstName,
			    Identities.LastName Ide_LastName,
				Identities.BusinessName Ide_BusinessName,
				Identities.StreetAddress Ide_StreetAddress,
			    Identities.StreetNumber Ide_StreetNumber,
			    Identities.ZipCode Ide_ZipCode,
			    ResCities.Code Ide_CityCode,
			    ResCities.NameEnglish Ide_City,
			    ResCountries.IsoCode Ide_CountryCode,
			    Identities.PhoneNumber Ide_PhoneNumber,
			    Identities.MobilePhoneNumber Ide_MobilePhoneNumber,
			    Identities.FaxNumber Ide_FaxNumber,
			    Identities.BirthDate Ide_BirthDate,
			    Identities.FiscalCode Ide_FiscalCode,
			    Identities.VatNumber1 Ide_VatNumber1,
			    Identities.VatNumber2 Ide_VatNumber2,
			    ResProv.NameEnglish Ide_Province,
			    ResProv.Code Ide_ProvinceCode,
			    BirthProv.Code Ide_BirthProvinceCode,
			    BirthProv.NameEnglish Ide_BirthProvince,
			    BirthCities.NameEnglish Ide_BirthCity,
				BirthCities.Code Ide_BirthCityCode,
 				BirthCountries.IsoCode Ide_BirthCountryCode,
				Identities.CertifiedEmail Ide_CertifiedEmail,
				Identities.Facebook Ide_Facebook,
				Identities.Skype Ide_Skype,
				Identities.Twitter Ide_Twitter,
				Notes.CustomerId Not_CustomerId, 
				Notes.Date Not_DateNote,
				Notes.Text Not_TextNote,
				cast((case isnull(PriceList_Customers.PriceListCode, '') when '' then 0 else 1 end) as bit) HasDefaultPriceList,
				coalesce(PriceList_Customers.PriceListCode, PriceList_Brand.PriceListCode ) PriceListCode,
				coalesce(PriceList_Customers.Name, PriceList_Brand.Name ) PriceListName
		  FROM [CUST_Subjects] Customers
			   inner join [CUST_SubjectIdentities] Identities on Identities.SubjectId=Customers.SubjectId								   
			   inner join [COMM_Brands] Brands on Brands.BrandId=Customers.ParentSubjectBrandId
			   left join [Users] Users on Users.UserId = Customers.UserId
			   left join [CUST_Subjects] Companies on Companies.SubjectId = Customers.ParentSubjectId and Companies.SubjectTypeId IN (1, 2)
			   left join [CUST_Cities] ResCities on ResCities.CityID=Identities.CityID 
			   left join [CUST_Provinces] ResProv on ResProv.ProvinceID=ResCities.ProvinceID
			   left join [CUST_Countries] ResCountries on ResCountries.CountryID=Identities.CountryID 
			   left join [CUST_Cities] BirthCities on BirthCities.CityID=Identities.BirthCityID
			   left join [CUST_Provinces] BirthProv on BirthProv.ProvinceID=BirthCities.ProvinceID
			   left join [CUST_Countries] BirthCountries on BirthCountries.CountryID=Identities.BirthCountryID
			   left join [CUST_CustomerNotes] Notes on ( @NotesVisible=1 and Notes.CustomerId=Customers.SubjectId)
			   left join [COMM_PriceLists] PriceList_Brand on Brands.PriceListID=PriceList_Brand.PriceListID	
			   left join [COMM_PriceLists] PriceList_Customers on Customers.PriceListID=PriceList_Customers.PriceListID			  
		 WHERE (@CustomerCode is null or Customers.SubjectCode=@CustomerCode AND Customers.SubjectTypeId = 4)
		   	   
     
     END
end



GO
COMMIT
GO
