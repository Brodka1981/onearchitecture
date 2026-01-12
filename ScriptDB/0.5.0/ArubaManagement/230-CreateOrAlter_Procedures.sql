--DeleteContractSignature Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DeleteContractSignature')
	EXEC('CREATE PROCEDURE dbo.DeleteContractSignature as set nocount on;')
GO

ALTER PROCEDURE [dbo].[DeleteContractSignature]
	@ContractSignatureID int,
	@ContractCode varchar(32),
	@CompanyID int,
	@Version int,
	@CustomerID int
AS
BEGIN

	DELETE FROM [dbo].[LEGL_ContractSignatures] 
		WHERE [ContractSignatureID] = @ContractSignatureID AND [ContractCode] = @ContractCode AND [CompanyID] = @CompanyID
		AND [Version] = @Version AND [CustomerID] = @CustomerID

END
GO

--GetAuthUserRoleIds Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAuthUserRoleIds')
	EXEC('CREATE PROCEDURE dbo.GetAuthUserRoleIds as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetAuthUserRoleIds]
	@Username VARCHAR(64)
AS
BEGIN
    SELECT RoleID FROM [dbo].[AUTH_UserRoles]
        WHERE Username = @Username
END
GO


--GetCities Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCities')
	EXEC('CREATE PROCEDURE dbo.GetCities as set nocount on;')
GO

ALTER procedure [dbo].[GetCities]
	@IsoCodes nvarchar(2000)
As
Begin

	Declare @selectAll int
		Set @selectAll = 0

	if @IsoCodes is null or @IsoCodes = ''
	Begin
		Set @selectAll = 1
	end

	Select CityID,c.[ProvinceID], ISNULL(c.CountryID,p.CountryID) as CountryID, c.[Code], c.[NameEnglish]
		from [dbo].[CUST_Cities] as c left join
		[dbo].[CUST_Provinces] as p on c.ProvinceID = p.ProvinceID
		where 
		ISNULL(c.CountryID,p.CountryID) in 
		(
			Select CountryID
			From [dbo].[CUST_Countries]
			Where CHARINDEX(IsoCode, @IsoCodes) > 0 or (1=@selectAll)
		)
End
GO


--GetCityByCode Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCityByCode')
	EXEC('CREATE PROCEDURE dbo.GetCityByCode as set nocount on;')
GO

ALTER procedure [dbo].[GetCityByCode]
	@Code varchar(64)
as
Begin
	select * from [dbo].[CUST_Cities] where code = @Code
end
GO


--GetCityByName Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCityByName')
	EXEC('CREATE PROCEDURE dbo.GetCityByName as set nocount on;')
GO

ALTER procedure [dbo].[GetCityByName]
@Name varchar(512)
as
Begin
	select * from [dbo].[CUST_Cities] where NameEnglish = @Name
end
GO


--GetCommPackagesDetails Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCommPackagesDetails')
	EXEC('CREATE PROCEDURE dbo.GetCommPackagesDetails as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetCommPackagesDetails]
	@PackageID int
AS
BEGIN

	SELECT Packages.PackageID,Packages.Description,Packages.StatusID,convert(char,Packages.Version) Version,Packages.IsStandalone,
		   Products.PackageID Prod_PackageID,Products.ProductID Prod_ProductID,Products.Description Prod_Description,Status.Description Prod_Status,ProductFamilies.Name Prod_ProductFamily,
		   PriceListElements.PackageID PriceLE_PackageID,PriceListElements.PriceListelementID PriceLE_PriceListelementID, PriceListElements.ActivationPrice PriceLE_ActivationPrice,PriceListElements.BillingTypeID PriceLE_BillingTypeID,
		   PriceListElements.DateBeginValidity PriceLE_DateBeginValidity,PriceListElements.DateEndValidity PriceLE_DateEndValidity,
		   PriceListElements.Price PriceLE_Price,PriceListElements.PriceTypeID PriceLE_PriceTypeID,convert(char,PriceListElements.Version) PriceLE_Version	   	   
	  FROM dbo.COMM_Packages Packages LEFT JOIN
		   dbo.COMM_PriceListElements PriceListElements ON Packages.PackageID = PriceListElements.PackageID LEFT JOIN	   
		   dbo.COMM_Products Products ON Products.PackageID=Packages.PackageID LEFT JOIN
		   dbo.COMM_Status Status ON Status.StatusID=Products.StatusID LEFT JOIN
		   dbo.COMM_ProductFamilies ProductFamilies ON Products.ProductFamilyID=ProductFamilies.ProductFamilyID 
	 WHERE (@PackageID is null or Packages.PackageID=@PackageID)  
 
END
GO


--GetContractContents Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetContractContents')
	EXEC('CREATE PROCEDURE dbo.GetContractContents as set nocount on;')
GO

ALTER Procedure [dbo].[GetContractContents]
	@ContractCode nvarchar(32),
	@CompanyID int,
	@Version int
As
Begin
	select LanguageID, Text, DownloadUrl 
	from [dbo].[LEGL_ContractContents] 
	where ContractCode=@ContractCode and CompanyID=@CompanyId and Version=@Version
End
GO


--GetContractSignature Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetContractSignature')
	EXEC('CREATE PROCEDURE dbo.GetContractSignature as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetContractSignature]
	@ContractSignatureID int,
	@ContractCode varchar(32),
	@CompanyID int,
	@Version int,
	@CustomerID int
AS
BEGIN
	SELECT * FROM [dbo].[LEGL_ContractSignatures]
	WHERE [ContractSignatureID] = @ContractSignatureID AND [ContractCode] = @ContractCode AND [CompanyID] = @CompanyID
		AND [Version] = @Version AND [CustomerID] = @CustomerID
END
GO


--GetContractSignatures Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetContractSignatures')
	EXEC('CREATE PROCEDURE dbo.GetContractSignatures as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetContractSignatures]
@CustomerID INT
AS
BEGIN
	SELECT * FROM [dbo].[LEGL_ContractSignatures]
	WHERE [CustomerID] = @CustomerID
END

GO


--GetCountries Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCountries')
	EXEC('CREATE PROCEDURE dbo.GetCountries as set nocount on;')
GO

ALTER procedure [dbo].[GetCountries]
@IsoCodes nvarchar(2000)
As
Begin

IF @IsoCodes IS NULL OR @IsoCodes = ''
	BEGIN
		SELECT CountryID, IsoCode, PhonePrefix, NameEnglish, ITFCCode
		FROM [dbo].[CUST_Countries]
	END
	ELSE BEGIN
		SELECT CountryID, IsoCode, PhonePrefix, NameEnglish, ITFCCode
		FROM [dbo].[CUST_Countries]
		WHERE CHARINDEX(IsoCode, @IsoCodes) > 0
	END
end
GO


--GetCustomerDetail Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCustomerDetail')
	EXEC('CREATE PROCEDURE dbo.GetCustomerDetail as set nocount on;')
GO

ALTER procedure [dbo].[GetCustomerDetail]
	@CustomerID int,
	@Login varchar
as
Begin
	
    IF @CustomerID is not null or @Login is not null
    BEGIN
	
		SELECT Users.Username login,Customers.CompanyId,Customers.CustomerId,Customers.CustomerTypeID,
			   Identities.IdentityTypeId Ide_IdentityTypeId,
			   Identities.Email Ide_Email,Identities.SecondaryEmail Ide_SecondaryEmail,Identities.Gender Ide_Gender,
			   Identities.FirstName Ide_FirstName,Identities.LastName Ide_LastName,
			   Identities.BusinessName Ide_BusinessName,Identities.StreetAddress Ide_StreetAddress,
			   Identities.StreetNumber Ide_StreetNumber,Identities.ZipCode Ide_ZipCode,
			   ResCities.Code Ide_CityCode,ResCities.NameEnglish Ide_City,ResCountries.ITFCCode Ide_CityCode,
			   Identities.PhoneNumber Ide_PhoneNumber,Identities.MobilePhoneNumber Ide_MobilePhoneNumber,
			   Identities.FaxNumber Ide_FaxNumber,Identities.BirthDate Ide_BirthDate,
			   Identities.FiscalCode Ide_FiscalCode,Identities.VatNumber1 Ide_VatNumber1,Identities.VatNumber2 Ide_VatNumber2,
			   ResProv.NameEnglish Ide_Province,ResProv.Code Ide_ProvinceCode,
			   BirthProv.Code Ide_BirthProvinceCode,BirthProv.NameEnglish Ide_BirthProvince,
			   BirthCities.NameEnglish Ide_BirthCity,
			   Notes.CustomerId Not_CustomerId, Notes.Date Not_DateNote,Notes.Text Not_TextNote
		  FROM [CUST_Customers] Customers
			   inner join [CUST_CustomerIdentities] Identities on Identities.CustomerId=Customers.CustomerId					
			   left join [CUST_Users] Users on Customers.UserId=Users.UserId
			   left join [CUST_Cities] ResCities on ResCities.CityID=Identities.CityID 
			   left join [CUST_Provinces] ResProv on ResProv.ProvinceID=ResCities.ProvinceID
			   left join [CUST_Countries] ResCountries on ResCountries.CountryID=Identities.CountryID 
			   left join [CUST_Cities] BirthCities on BirthCities.CityID=Identities.BirthCityID
			   left join [CUST_Provinces] BirthProv on BirthProv.ProvinceID=BirthCities.ProvinceID
			   left join [CUST_Countries] BirthCountries on BirthCountries.CountryID=Identities.BirthCountryID
			   left join [CUST_CustomerNotes] Notes on Notes.CustomerId=Customers.CustomerId
		 WHERE (@CustomerID is null or Customers.CustomerId=@CustomerID)
		   AND (@Login is null or Users.Username=@Login)
     
     END
end
GO


--GetLatestContractSignature Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLatestContractSignature')
	EXEC('CREATE PROCEDURE dbo.GetLatestContractSignature as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetLatestContractSignature]
	@ContractCode VARCHAR(32),
	@SignatureContent NVARCHAR(256),
	@CustomerID INT = null
AS
BEGIN
	SELECT TOP 1 * FROM [dbo].[LEGL_ContractSignatures]
	WHERE (@CustomerID is null or [CustomerID] = @CustomerID)
		AND [ContractCode] = @ContractCode
		AND [SignatureContent] = @SignatureContent
	ORDER BY COALESCE([ModifiedOnUtc], [CreatedOnUtc]) DESC
END
GO


--GetLegacyByFlowAndStep Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLegacyByFlowAndStep')
	EXEC('CREATE PROCEDURE dbo.GetLegacyByFlowAndStep as set nocount on;')
GO

ALTER Procedure [dbo].[GetLegacyByFlowAndStep]
@StepID int = null,
@WorkflowID varchar(64),
@CompanyID int
as
Begin
	select legContracts.CompanyID, legContracts.ContractCode,workflowContract.IsMandatory, workflowContract.IsPreselected,workflowContract.RelativeIndex,workflowContract.IsLinkOnly,
	contractRelation.Version,workflowContract.AvailableOptions
	from vLatestContracts legContracts inner join 
		[dbo].[LEGL_WorkflowContractRelations] contractRelation on 
			legContracts.ContractCode = contractRelation.ContractCode and 
			legContracts.CompanyID = contractRelation.CompanyID and 
			legContracts.Version = contractRelation.Version  inner join
		[dbo].[LEGL_WorkflowContracts] workflowContract on 
			workflowContract.WorkflowContractID = contractRelation.WorkflowContractID
	Where legContracts.CompanyID = @CompanyID and workflowContract.WorkflowID = @WorkflowID and 
		((@StepID IS NULL and workflowContract.StepID is null) OR workflowContract.StepID = @StepID) 
END
GO


--GetLegacyByProductFamily Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLegacyByProductFamily')
	EXEC('CREATE PROCEDURE dbo.GetLegacyByProductFamily as set nocount on;')
GO

ALTER Procedure [dbo].[GetLegacyByProductFamily]
	@ProductFamilyID int,
	@ProductID int = null,
	@ArticleID int = null
As
Begin
	select 
		c.ContractCode, 
		c.CompanyID, 
		c.Version, 
		p.IsMandatory, 
		p.IsPreselected,
		p.RelativeIndex,
		p.IsLinkOnly,
		p.AvailableOptions
	from [dbo].vLatestContracts as c inner join
		 [dbo].[LEGL_ProductContractRelations] as r on (c.ContractCode = r.ContractCode and c.CompanyID = r.CompanyID and c.Version = r.Version)
		 inner join [dbo].[LEGL_ProductContracts] as p on p.ProductContractID = r.ProductContractID	 
	where 
		p.ProductFamilyID = @ProductFamilyID and
		((@ProductID IS NULL and p.ProductID is null) OR p.ProductID = @ProductID) and 
		((@ArticleID IS NULL and p.ArticleID is null) OR p.ArticleID = @ArticleID) 
End
GO


--GetNotificationsEvent Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNotificationsEvent')
	EXEC('CREATE PROCEDURE dbo.GetNotificationsEvent as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetNotificationsEvent]
		@CountOnly bit,
		@CustomerID int,
		@NotificationTypeID int,
		@ProductFamilyID int,
		@ProductID int,
		@ServiceTypeID int,
		@IsExpired bit,
		@IsRead bit,
		@SortBy varchar(50),
		@SortMode varchar(50),
		@CurrentPage int,
		@PageSize int,	
		@TotRec INT = NULL OUTPUT
		
	AS
	BEGIN

	SELECT @TotRec=COUNT(*)
			  FROM [dbo].[NOTF_NotificationEvent] as NotificationEvent inner join 
				   [dbo].[NOTF_Notification] Notification on NotificationEvent.NotificationID=Notification.NotificationID  
			 WHERE (@CustomerID is null or NotificationEvent.CustomerID=@CustomerID) 
			   AND (@NotificationTypeID is null or Notification.NotificationTypeID=@NotificationTypeID)
			   AND (@ProductFamilyID is null or Notification.ProductFamilyID=@ProductFamilyID)
			   AND (@ProductID is null or Notification.ProductID=@ProductID)
			   AND (@ServiceTypeID is null or Notification.ServiceTypeID=@ServiceTypeID)
			   AND (@IsExpired is null or NotificationEvent.IsExpired=@IsExpired)
			   AND (@IsRead is null or NotificationEvent.IsRead=@IsRead)	

		select A.*,EventParameters.NotificationEventID Par_NotificationEventID,
			   EventParameters.ParameterName Par_ParameterName,EventParameters.ParameterValue Par_ParameterValue,
			   Parameters.IsMandatory Par_IsMandatory,ParameterTypes.ParameterTypeID Par_ParameterTypeID,
			   ParameterTypes.Description Par_ParameterTypeDescription	  
		  from(
				 SELECT NotificationEventID,Notification.NotificationID,NotificationEvent.CompanyID,
					   NotificationEvent.CustomerID,NotificationEvent.NotifiedOnUtc,NotificationEvent.IsRead,
					   NotificationEvent.IsExpired,NotificationEvent.OrderID,Notification.ServiceTypeID,
					   NotificationEvent.ServiceID,Notification.Description,Notification.NotificationTypeID,
					   Notification.ProductFamilyID,Notification.ProductID,
					   ServiceTypes.ServiceTypeName,
					   ROW_NUMBER() OVER ( ORDER BY
											  CASE  WHEN @SortBy='NotifiedOnUtc' and @SortMode='asc' then NotificationEvent.NotifiedOnUtc END ASC,
											  CASE  WHEN @SortBy='NotifiedOnUtc' and @SortMode='desc' then NotificationEvent.NotifiedOnUtc END DESC																			  
											   ) AS RowNum
				  FROM [dbo].[NOTF_NotificationEvent] as NotificationEvent inner join 
					   [dbo].[NOTF_Notification] Notification on NotificationEvent.NotificationID=Notification.NotificationID left join				  
					   [dbo].[SERV_ServiceTypes] ServiceTypes on ServiceTypes.ServiceTypeID=Notification.ServiceTypeID 
				 WHERE (@CustomerID is null or NotificationEvent.CustomerID=@CustomerID) 
				   AND (@NotificationTypeID is null or Notification.NotificationTypeID=@NotificationTypeID)
				   AND (@ProductFamilyID is null or Notification.ProductFamilyID=@ProductFamilyID)
				   AND (@ProductID is null or Notification.ProductID=@ProductID)
				   AND (@ServiceTypeID is null or Notification.ServiceTypeID=@ServiceTypeID)
				   AND (@IsExpired is null or NotificationEvent.IsExpired=@IsExpired)
				   AND (@IsRead is null or NotificationEvent.IsRead=@IsRead)	  
		) as A left join
			[NOTF_NotificationEventParameters] EventParameters 
				on EventParameters.NotificationEventID=A.NotificationEventID left join 
			   [dbo].[NOTF_Parameters] Parameters on 
					EventParameters.NotificationID=Parameters.NotificationID and 
					EventParameters.ParameterName=Parameters.ParameterName left join
			   [dbo].[NOTF_ParameterTypes] ParameterTypes on 
					ParameterTypes.ParameterTypeID=Parameters.ParameterTypeID
		where (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
		  and (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))
		  and (@CountOnly is null or @CountOnly=0)		
		   	   
END
GO


--GetNotificationsEventParameters Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNotificationsEventParameters')
	EXEC('CREATE PROCEDURE dbo.GetNotificationsEventParameters as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetNotificationsEventParameters]
	@NotificationEventID int
AS
BEGIN
SELECT NotificationEventParameters.NotificationEventID,NotificationEventParameters.NotificationID, 
       NotificationEventParameters.ParameterName,NotificationEventParameters.ParameterValue,
       Parameters.ParameterTypeID,ParameterTypes.Description ParameterTypeDescription,Parameters.IsMandatory
  FROM ([dbo].[NOTF_NotificationEventParameters] NotificationEventParameters inner join 
       [dbo].[NOTF_Parameters] Parameters on 
			NotificationEventParameters.NotificationID=Parameters.NotificationID and 
			NotificationEventParameters.ParameterName=Parameters.ParameterName) inner join
	   [dbo].[NOTF_ParameterTypes] ParameterTypes on 
	        ParameterTypes.ParameterTypeID=Parameters.ParameterTypeID
 WHERE NotificationEventParameters.NotificationEventID=@NotificationEventID   
   
END
GO


--GetPaymentTypes Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAvailablePaymentTypes')
	EXEC('CREATE PROCEDURE dbo.GetAvailablePaymentTypes as set nocount on;')
GO

ALTER procedure [dbo].GetAvailablePaymentTypes
	@CompanyID int,
	@ProductFamilyID int,
	@ProductID int = null
as
Begin
	if((@ProductID is not null) and  (@ProductID > 0)) 
		BEGIN
			select [CompanyID],[ProductFamilyID],[ProductID],[PaymentTypeID],[Description],
			       [IsEnabled],[RedirectUrl],[RelativeIndex]
			  from [dbo].[COMM_AvailablePaymentTypes]
			 where CompanyID = @CompanyID
			   and ProductFamilyID = @ProductFamilyID
			   and ProductID = @ProductID
			   and IsEnabled = 1
		END
	else
		BEGIN
			select [CompanyID],[ProductFamilyID],[ProductID],[PaymentTypeID],[Description],
			       [IsEnabled],[RedirectUrl],[RelativeIndex]
			  from [dbo].[COMM_AvailablePaymentTypes]
			 where CompanyID = @CompanyID
			   and ProductFamilyID = @ProductFamilyID
			   and IsEnabled = 1
		END
end
GO


--GetPhonePrefixes Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPhonePrefixes')
	EXEC('CREATE PROCEDURE dbo.GetPhonePrefixes as set nocount on;')
GO

ALTER procedure [dbo].[GetPhonePrefixes]
As
Begin

	SELECT [PhonePrefix]	  
	  FROM [ArubaManagement].[dbo].[CUST_Countries]
	  order by LEN(PhonePrefix) desc

END
GO


--GetPreferences Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPreferences')
	EXEC('CREATE PROCEDURE dbo.GetPreferences as set nocount on;')
GO

ALTER procedure [dbo].[GetPreferences]
@CustomerID int
As
Begin

	select [Key],[Value]
		from [CUST_Preferences]
		where CustomerID=@CustomerID

END

GO


--GetProvinces Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProvinces')
	EXEC('CREATE PROCEDURE dbo.GetProvinces as set nocount on;')
GO

ALTER procedure [dbo].[GetProvinces]
	@IsoCodes nvarchar(2000)
As
Begin

	Declare @selectAll int
	Set @selectAll = 0

	if @IsoCodes is null or @IsoCodes = ''
	Begin
		Set @selectAll = 1
	end

	Select * from [dbo].[CUST_Provinces]
		where CountryID in (
		Select CountryID
		From [dbo].[CUST_Countries]
		Where CHARINDEX(IsoCode, @IsoCodes) > 0 or (1=@selectAll))

End
GO


--InsertContractContent Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertContractContent')
	EXEC('CREATE PROCEDURE dbo.InsertContractContent as set nocount on;')
GO

ALTER PROCEDURE [dbo].[InsertContractContent]
	@ContractCode varchar(32), 
	@CompanyID int, 
	@Version int, 
	@LanguageID int = null,
	@Text nvarchar(max),
	@DownloadUrl nvarchar(128) = null,
	@LanguageIsoCode nvarchar(3) = 'IT'
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    SET XACT_ABORT ON
	BEGIN TRANSACTION

	IF @LanguageIsoCode IS NULL
	BEGIN
		SET @LanguageIsoCode = 'IT'
	END
		

	DECLARE @SelectedLanguageID int
	SET @SelectedLanguageID = @LanguageID
	

	IF @LanguageID IS NULL 
	BEGIN
		SELECT @SelectedLanguageID = LanguageID  FROM [dbo].[SYST_Languages] WHERE IsoCode = @LanguageIsoCode
	END	
	

	--save content
	INSERT INTO [dbo].[LEGL_ContractContents]
			(ContractCode, CompanyID, [Version], LanguageID, [Text], DownloadUrl)
		VALUES
			(@ContractCode, @CompanyID, @Version, @SelectedLanguageID, @Text, @DownloadUrl)
	
	COMMIT TRANSACTION
	
END
GO


--InsertContractSignature Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertContractSignature')
	EXEC('CREATE PROCEDURE dbo.InsertContractSignature as set nocount on;')
GO

ALTER PROCEDURE [dbo].[InsertContractSignature]
	@ContractCode varchar(32),
	@CompanyID int,
	@Version int, 
	@CustomerID int,
	@SignedOnUtc datetime,
	@IsSigned bit,
	@SignatureIPAddress nvarchar(48),
	@SignatureContent nvarchar(256),
	@CreatedOnUtc datetime,
	@CreatedBy varchar(64),
	@WorkflowID varchar(64),
	@StepID int,
	@ProductFamilyID int,
	@ProductID int,
	@ArticleID int,
	@OrderID int,
	@ContractSignatureID int OUTPUT
AS
BEGIN

INSERT INTO [dbo].[LEGL_ContractSignatures]
           ([ContractCode]
           ,[CompanyID]
           ,[Version]
		   ,[CustomerID]
           ,[SignedOnUtc]
           ,[IsSigned]
           ,[SignatureIPAddress]
           ,[SignatureContent]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[WorkflowID]
           ,[StepID]
           ,[ProductFamilyID]
           ,[ProductID]
           ,[ArticleID]
           ,[OrderID])
     VALUES (@ContractCode,@CompanyID,@Version,@CustomerID,@SignedOnUtc,@IsSigned,@SignatureIPAddress,@SignatureContent,
	 @CreatedOnUtc, @CreatedBy, @WorkflowID, @StepID, @ProductFamilyID, @ProductID, @ArticleID, @OrderID)

SELECT @ContractSignatureID = @@IDENTITY

END
GO


--InsertNotificationEvent Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertNotificationEvent')
	EXEC('CREATE PROCEDURE dbo.InsertNotificationEvent as set nocount on;')
GO

ALTER PROCEDURE [dbo].[InsertNotificationEvent]
	@NotificationID int, 
	@CompanyID int = null, 
	@CustomerID int, 
	@NotifiedOnUtc datetime, 
	@IsRead bit, 
	@IsExpired bit, 
	@OrderID int = null, 	
	@ServiceID int = null, 
	@CreatedOnUtc datetime = null, 
	@CreatedBy varchar(64) = null,
	@ServerName nvarchar(50) = null,
	@ExpirationDate datetime = null
	
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    SET XACT_ABORT ON
	BEGIN TRANSACTION

	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_NotificationEvent] WHERE OrderID = @OrderID AND IsExpired = 0)	
	BEGIN
		Declare @NotificationEventID int;

		INSERT INTO [dbo].[NOTF_NotificationEvent]
			(NotificationID, CompanyID, CustomerID, NotifiedOnUtc, IsRead, IsExpired, OrderID, ServiceID, CreatedOnUtc, CreatedBy)
		VALUES
			(@NotificationID, @CompanyID, @CustomerID, @NotifiedOnUtc, @IsRead, @IsExpired, @OrderID, @ServiceID, @CreatedOnUtc, @CreatedBy)
		
		select @NotificationEventID = SCOPE_IDENTITY()
		

		INSERT INTO [dbo].[NOTF_NotificationEventParameters]
			(NotificationEventID, NotificationID, ParameterName, ParameterValue, CreatedOnUtc, CreatedBy)
		VALUES
			(@NotificationEventID, @NotificationID, 'ServerName', @ServerName, @CreatedOnUtc, @CreatedBy)

		INSERT INTO [dbo].[NOTF_NotificationEventParameters]
			(NotificationEventID, NotificationID, ParameterName, ParameterValue, CreatedOnUtc, CreatedBy)
		VALUES
			(@NotificationEventID, @NotificationID, 'ExpirationDate', convert(varchar, @ExpirationDate, 121), @CreatedOnUtc, @CreatedBy)

		INSERT INTO [dbo].[NOTF_NotificationEventParameters]
			(NotificationEventID, NotificationID, ParameterName, ParameterValue, CreatedOnUtc, CreatedBy)
		VALUES
			(@NotificationEventID, @NotificationID, 'OrderID', @OrderID, @CreatedOnUtc, @CreatedBy)
	END

	COMMIT TRANSACTION

	SELECT @NotificationEventID as 'NotificationEventID'
END
GO


--InsertOrUpdatePreferences Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertOrUpdatePreferences')
	EXEC('CREATE PROCEDURE dbo.InsertOrUpdatePreferences as set nocount on;')
GO

ALTER procedure [dbo].[InsertOrUpdatePreferences]
	@CustomerID int,
	@Key varchar(64),
	@Value nvarchar(max)
As
Begin

    IF NOT EXISTS(SELECT * FROM [dbo].[CUST_Preferences] WHERE [CustomerID]=@CustomerID and [Key]=@Key)
		BEGIN
			INSERT INTO [CUST_Preferences] ([CustomerID],[Key],[Value])
			VALUES (@CustomerID,@Key,@Value)
		END
	ELSE
		BEGIN
			UPDATE [CUST_Preferences] 			
			   SET [Value]=@Value
			 WHERE [CustomerID]=@CustomerID
			   AND [Key]=@Key
		END
	
END
GO


--InsertProductContract Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertProductContract')
	EXEC('CREATE PROCEDURE dbo.InsertProductContract as set nocount on;')
GO

ALTER PROCEDURE [dbo].[InsertProductContract]
	@ContractCode varchar(32), 
	@CompanyID int, 
	@Version int, 
	@CreatedOnUtc datetime, 
	@CreatedBy varchar(64),
	@ProductFamilyID int = null,
	@ProductID int = null,
	@ArticleID int = null,
	@RelativeIndex int,
	@IsMandatory bit,
	@IsPreselected bit,
	@IsLinkOnly bit,
    @AvailableOptions int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    SET XACT_ABORT ON
	BEGIN TRANSACTION

		--insert Contract
		INSERT INTO [dbo].[LEGL_Contracts]
			   ([ContractCode], [CompanyID], [Version], [CreatedOnUtc], [CreatedBy])
		 VALUES
			   (@ContractCode, @CompanyID, @Version, @CreatedOnUtc, @CreatedBy)


		--insert ProductContract
		INSERT INTO [dbo].[LEGL_ProductContracts]
			(ProductFamilyID, ProductID, ArticleID, RelativeIndex, IsMandatory, IsPreselected, IsLinkOnly, CratedOnUtc, CreatedBy, AvailableOptions)
		VALUES
			(@ProductFamilyID, @ProductID, @ArticleID, @RelativeIndex, @IsMandatory, @IsPreselected, @IsLinkOnly, @CreatedOnUtc, @CreatedBy, @AvailableOptions)
	
		DECLARE @ProductContractID int
		SELECT @ProductContractID = scope_identity()
	
		--insert relation Contract-ProductContract
		INSERT INTO [dbo].[LEGL_ProductContractRelations]
			(ContractCode, CompanyID, Version, ProductContractID)
		VALUES
			(@ContractCode, @CompanyID, @Version, @ProductContractID)
	
	COMMIT TRANSACTION
	
END
GO


--InsertWorkflowContract Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertWorkflowContract')
	EXEC('CREATE PROCEDURE dbo.InsertWorkflowContract as set nocount on;')
GO

ALTER PROCEDURE [dbo].[InsertWorkflowContract]
	@ContractCode varchar(32), 
	@CompanyID int, 
	@Version int, 
	@CreatedOnUtc datetime, 
	@CreatedBy varchar(64),
	@WorkflowID varchar(64),
	@StepID int = null,
	@RelativeIndex int,
	@IsMandatory bit,
	@IsPreselected bit,
	@IsLinkOnly bit,
    @AvailableOptions int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    SET XACT_ABORT ON
	BEGIN TRANSACTION

		--insert Contract
		INSERT INTO [dbo].[LEGL_Contracts]
			   ([ContractCode], [CompanyID], [Version], [CreatedOnUtc], [CreatedBy])
		 VALUES
			   (@ContractCode, @CompanyID, @Version, @CreatedOnUtc, @CreatedBy)


		--insert WorkflowContract
		INSERT INTO [dbo].[LEGL_WorkflowContracts]
			(WorkflowID, StepID, RelativeIndex, IsMandatory, IsPreselected, IsLinkOnly, CreatedOnUtc, CreatedBy, AvailableOptions)
		VALUES
			(@WorkflowID, @StepID, @RelativeIndex, @IsMandatory, @IsPreselected, @IsLinkOnly, @CreatedOnUtc, @CreatedBy, @AvailableOptions)
	
		DECLARE @WorkflowContractID int
		SELECT @WorkflowContractID = scope_identity()
	
		--insert relation Contract-WorkflowContract
		INSERT INTO [dbo].[LEGL_WorkflowContractRelations]
			(ContractCode, CompanyID, Version, WorkflowContractID)
		VALUES
			(@ContractCode, @CompanyID, @Version, @WorkflowContractID)
	
	COMMIT TRANSACTION
	
END

GO


--IsAnyCountry Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'IsAnyCountry')
	EXEC('CREATE PROCEDURE dbo.IsAnyCountry as set nocount on;')
GO

ALTER procedure [dbo].[IsAnyCountry]
	@IsoCode varchar(64),
	@IsExists bit output
as
begin

	If exists (select 1 from [dbo].[CUST_Countries] where [IsoCode] = @IsoCode)
		set @IsExists=1
	Else
		set @IsExists=0
	end

GO


--IsCityMappedWithProvinceAndCountry Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'IsCityMappedWithProvinceAndCountry')
	EXEC('CREATE PROCEDURE dbo.IsCityMappedWithProvinceAndCountry as set nocount on;')
GO

ALTER procedure [dbo].[IsCityMappedWithProvinceAndCountry]
	@CityCode varchar(64),
	@ProvinceCode varchar(64),
	@CountryCode varchar(64),
	@IsExists bit output
as
begin

	If exists (select 1 from [dbo].[CUST_Cities] city inner join [dbo].[CUST_Provinces] province on city.ProvinceID = province.ProvinceID inner join [dbo].[CUST_Countries] country on province.CountryID = country.[CountryID] where city.Code = @CityCode and province.Code = @ProvinceCode and country.IsoCode = @CountryCode)
		set @IsExists=1
	Else
		set @IsExists=0
	end

GO


--IsOperationAuthorized Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'IsOperationAuthorized')
	EXEC('CREATE PROCEDURE dbo.IsOperationAuthorized as set nocount on;')
GO

ALTER PROCEDURE [dbo].[IsOperationAuthorized]
	@ServiceName VARCHAR(64),
	@OperationName VARCHAR(64),
	@RoleID INT
AS
BEGIN

	SELECT CAST(
	   CASE WHEN EXISTS(
		   SELECT * 
		   FROM [dbo].[AUTH_OperationAuthorizations] AS auth 
		   INNER JOIN [dbo].[AUTH_Operations] AS operations ON auth.OperationID = operations.OperationID
		   WHERE [RoleID] = @RoleID AND [IsAllowed] = 1 AND @ServiceName = operations.ServiceName AND @OperationName = operations.OperationName
	   )
		   THEN 1 
	   ELSE 0 
	   END 
	AS BIT)

END
GO


--IsProvinceMappedWithCountry Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'IsProvinceMappedWithCountry')
	EXEC('CREATE PROCEDURE dbo.IsProvinceMappedWithCountry as set nocount on;')
GO

ALTER procedure [dbo].[IsProvinceMappedWithCountry]
	@ProvinceCode varchar(64),
	@CountryCode varchar(64),
	@IsExists bit output
as
begin

	If exists (select 1 from [dbo].[CUST_Provinces] p inner join [dbo].[CUST_Countries] c on p.CountryID = c.CountryID where p.Code = @ProvinceCode and c.IsoCode = @CountryCode)
		set @IsExists=1
	Else
		set @IsExists=0
	end
GO


--UpdateContractSignature Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateContractSignature')
	EXEC('CREATE PROCEDURE dbo.UpdateContractSignature as set nocount on;')
GO

ALTER PROCEDURE [dbo].[UpdateContractSignature]
	@ContractSignatureID int,
	@ContractCode varchar(32),
	@CompanyID int,
	@Version int,
	@CustomerID int,
	@SignedOnUtc datetime,
	@IsSigned bit,
	@SignatureIPAddress nvarchar(48),
	@SignatureContent nvarchar(256),
	@ModifiedOnUtc datetime,
	@ModifiedBy varchar(64),
	@WorkflowID varchar(64),
	@StepID int,
	@ProductFamilyID int,
	@ProductID int,
	@ArticleID int,
	@OrderID int
AS
BEGIN

	UPDATE [dbo].[LEGL_ContractSignatures]
	SET   [SignedOnUtc] = @SignedOnUtc, [IsSigned] = @IsSigned, 
		  [SignatureIPAddress] = @SignatureIPAddress, [SignatureContent] = @SignatureContent,
		  [ModifiedOnUtc] = @ModifiedOnUtc, [ModifiedBy] = @ModifiedBy, [WorkflowID] = @WorkflowID,
		  [StepID] = @StepID, [ProductFamilyID] = @ProductFamilyID, [ProductID] = @ProductID, [ArticleID] = @ArticleID, [OrderID] = @OrderID
	WHERE [ContractSignatureID] = @ContractSignatureID AND [ContractCode] = @ContractCode AND [CompanyID] = @CompanyID
	AND [Version] = @Version AND [CustomerID] = @CustomerID

END


GO


--UpdateNotificationEvent Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateNotificationEvent')
	EXEC('CREATE PROCEDURE dbo.UpdateNotificationEvent as set nocount on;')
GO

ALTER PROCEDURE [dbo].[UpdateNotificationEvent]
	@NotificationEventID int,
	@NotificationID int,
	@CompanyID int,
	@CustomerID int,
	@NotifiedOnUtc datetime,
	@IsRead bit,
	@IsExpired bit,
	@OrderID int,
	@ServiceID int,
	@ModifiedBy varchar(64),
	@ModifiedOnUtc datetime
AS
BEGIN

	UPDATE [dbo].[NOTF_NotificationEvent]
	SET    [NotificationID]=@NotificationID,
		   [CompanyID]=@CompanyID,
		   [CustomerID]=@CustomerID,
		   [NotifiedOnUtc]=@NotifiedOnUtc,
		   [IsRead]=@IsRead,
		   [IsExpired]=@IsExpired,
		   [OrderID]=@OrderID,	   
		   [ServiceID]=@ServiceID,
		   [ModifiedBy]=@ModifiedBy,
		   [ModifiedOnUtc]=@ModifiedOnUtc
	WHERE [NotificationEventID]=@NotificationEventID
END
GO


--UpdateNotificationEventAsExpired Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateNotificationEventAsExpired')
	EXEC('CREATE PROCEDURE dbo.UpdateNotificationEventAsExpired as set nocount on;')
GO

ALTER PROCEDURE [dbo].[UpdateNotificationEventAsExpired]
	@NotificationEventID int,
	@ModifiedBy varchar(64),
	@ModifiedOnUtc datetime

AS
BEGIN

	UPDATE [dbo].[NOTF_NotificationEvent]
	   SET [IsExpired]=1,
	       [ReadOnUtc]=GETDATE(),
	       [ModifiedBy]=@ModifiedBy,
	       [ModifiedOnUtc]=@ModifiedOnUtc
	 WHERE [NotificationEventID]=@NotificationEventID
	 
END
GO


--UpdateNotificationEventAsRead Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateNotificationEventAsRead')
	EXEC('CREATE PROCEDURE dbo.UpdateNotificationEventAsRead as set nocount on;')
GO

ALTER PROCEDURE [dbo].[UpdateNotificationEventAsRead]
	@NotificationEventID int,
	@ModifiedBy varchar(64),
	@ModifiedOnUtc datetime

AS
BEGIN

	UPDATE [dbo].[NOTF_NotificationEvent]
	   SET [IsRead]=1,
	       [ReadOnUtc]=GETDATE(),
	       [ModifiedBy]=@ModifiedBy,
	       [ModifiedOnUtc]=@ModifiedOnUtc
	 WHERE [NotificationEventID]=@NotificationEventID
	 
END
GO

