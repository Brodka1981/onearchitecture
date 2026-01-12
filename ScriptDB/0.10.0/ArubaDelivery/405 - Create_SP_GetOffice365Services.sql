USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[ChangeSslCertificateServiceStatus]    Script Date: 03/26/2015 15:41:18 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOffice365Services')
	DROP PROCEDURE dbo.[GetOffice365Services]
GO

CREATE PROCEDURE [dbo].[GetOffice365Services]
	@ServiceID Int,
	@Office365ServiceStatusID int ,
	@CompanyName varchar(100) ,
	@FirstName varchar(50) ,
	@LastName varchar(50) ,
	@Address1 varchar(100) ,
	@Address2 varchar(100) ,
	@Country varchar(100) ,
	@City varchar(50) ,
	@Province varchar(10) ,
	@ZipCode varchar(20) ,
	@Phone varchar(20) ,
	@PrimaryDomainName varchar(100) ,
	@EmailAddress varchar(255) ,
	@Quantity int ,
	@CreatedOnUtc_FROM datetime ,
	@CreatedOnUtc_TO datetime ,
	@CreatedBy varchar(64) ,
	@ProvisionedOnUtc_FROM datetime ,
	@ProvisionedOnUtc_TO datetime ,
	@ProvisionedBy varchar(64),
	@UserID int,--ID LOGIN
	@CustomerID int,--ID Anagrafica
	
	@ExpireOnUtc_FROM datetime ,
	@ExpireOnUtc_TO datetime ,

	@OrderID int,
	@ClassOfServiceID INT,

	@CurrentPage int,
	@PageSize int,
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	  
		SELECT @TotRec = COUNT(o.[ServiceID])		
	    FROM [dbo].[Office365Services] o
	    Inner join dbo.Services S on o.ServiceID = S.ServiceID
		WHERE 
			(@ServiceID IS NULL OR o.ServiceID = @ServiceID)
			AND
			(@OrderID IS NULL OR s.OrderID = @OrderID)
			AND
			(@ClassOfServiceID IS NULL OR s.ClassOfServiceID = @ClassOfServiceID)
			AND
			(@Office365ServiceStatusID IS NULL OR s.ServiceStatusID = @Office365ServiceStatusID)
			AND
			(@CompanyName IS NULL OR o.CompanyName = @CompanyName)
			AND
			(@FirstName IS NULL OR o.FirstName = @FirstName)
			AND
			(@LastName IS NULL OR o.LastName = @LastName)
			AND
			(@Address1 IS NULL OR o.Address1 = @Address1)
			AND
			(@Address2 IS NULL OR o.Address2 = @Address2)
			AND
			(@Country IS NULL OR o.Country = @Country)
			AND
			(@City IS NULL OR o.City = @City)
			AND
			(@Province IS NULL OR o.Province = @Province)
			AND
			(@ZipCode IS NULL OR o.ZipCode = @ZipCode)
			AND
			(@Phone IS NULL OR o.Phone = @Phone)
			AND
			(@PrimaryDomainName IS NULL OR o.PrimaryDomainName = @PrimaryDomainName)
			AND
			(@EmailAddress IS NULL OR o.EmailAddress = @EmailAddress)
			AND
			(@Quantity IS NULL OR s.Quantity = @Quantity)
			AND
			(@CreatedOnUtc_FROM IS NULL OR o.CreatedOnUtc >= @CreatedOnUtc_FROM)
			AND
			(@CreatedOnUtc_TO IS NULL OR o.CreatedOnUtc <= @CreatedOnUtc_TO)
			AND
			(@CreatedBy IS NULL OR o.CreatedBy = @CreatedBy)
			AND
			(@ProvisionedBy IS NULL OR o.ProvisionedBy = @ProvisionedBy)
			AND
			(@ProvisionedOnUtc_FROM IS NULL OR o.ProvisionedOnUtc >= @ProvisionedOnUtc_FROM)
			AND
			(@ProvisionedOnUtc_TO IS NULL OR o.ProvisionedOnUtc <= @ProvisionedOnUtc_TO)
			AND
			(@ExpireOnUtc_FROM IS NULL OR S.ExpiresOnUtc >= @ExpireOnUtc_FROM)
			AND
			(@ExpireOnUtc_TO IS NULL OR S.ExpiresOnUtc <= @ExpireOnUtc_TO)
			AND
			(@UserID IS NULL OR o.UserID = @UserID)
			AND
			(@CustomerID IS NULL OR s.CustomerID = @CustomerID)
----------------------------------------------------------------------------------------------------

	   ;WITH CTE_OfficeServices AS (
	   SELECT o.[ServiceID] ,S.ServiceStatusID ,[CompanyName],[FirstName]
			  ,[LastName] ,[Address1] ,[Address2] ,[Country] ,[City] ,[Province] ,[ZipCode]
			  ,[Phone],[PrimaryDomainName] ,[EmailAddress] ,S.Quantity
			  ,[CreatedOnUtc] ,[CreatedBy] ,[ProvisionedOnUtc] ,[ProvisionedBy],S.ExpiresOnUtc,

			  ROW_NUMBER() OVER ( ORDER BY o.ServiceID ASC) AS RowNum
	    FROM [dbo].[Office365Services] o
	    Inner join dbo.Services S on o.ServiceID = S.ServiceID
		WHERE 
				(@ServiceID IS NULL OR o.ServiceID = @ServiceID)
				AND
				(@OrderID IS NULL OR s.OrderID = @OrderID)
				AND
				(@ClassOfServiceID IS NULL OR s.ClassOfServiceID = @ClassOfServiceID)
				AND
				(@Office365ServiceStatusID IS NULL OR s.ServiceStatusID = @Office365ServiceStatusID)
				AND
				(@CompanyName IS NULL OR o.CompanyName = @CompanyName)
				AND
				(@FirstName IS NULL OR o.FirstName = @FirstName)
				AND
				(@LastName IS NULL OR o.LastName = @LastName)
				AND
				(@Address1 IS NULL OR o.Address1 = @Address1)
				AND
				(@Address2 IS NULL OR o.Address2 = @Address2)
				AND
				(@Country IS NULL OR o.Country = @Country)
				AND
				(@City IS NULL OR o.City = @City)
				AND
				(@Province IS NULL OR o.Province = @Province)
				AND
				(@ZipCode IS NULL OR o.ZipCode = @ZipCode)
				AND
				(@Phone IS NULL OR o.Phone = @Phone)
				AND
				(@PrimaryDomainName IS NULL OR o.PrimaryDomainName = @PrimaryDomainName)
				AND
				(@EmailAddress IS NULL OR o.EmailAddress = @EmailAddress)
				AND
				(@Quantity IS NULL OR s.Quantity = @Quantity)
				AND
				(@CreatedOnUtc_FROM IS NULL OR o.CreatedOnUtc >= @CreatedOnUtc_FROM)
				AND
				(@CreatedOnUtc_TO IS NULL OR o.CreatedOnUtc <= @CreatedOnUtc_TO)
				AND
				(@CreatedBy IS NULL OR o.CreatedBy = @CreatedBy)
				AND
				(@ProvisionedBy IS NULL OR o.ProvisionedBy = @ProvisionedBy)
				AND
				(@ProvisionedOnUtc_FROM IS NULL OR o.ProvisionedOnUtc >= @ProvisionedOnUtc_FROM)
				AND
				(@ProvisionedOnUtc_TO IS NULL OR o.ProvisionedOnUtc <= @ProvisionedOnUtc_TO)
				AND
				(@ExpireOnUtc_FROM IS NULL OR S.ExpiresOnUtc >= @ExpireOnUtc_FROM)
				AND
				(@ExpireOnUtc_TO IS NULL OR S.ExpiresOnUtc <= @ExpireOnUtc_TO)
				AND
				(@UserID IS NULL OR o.UserID = @UserID)
				AND
				(@CustomerID IS NULL OR s.CustomerID = @CustomerID)
			)			

		SELECT [ServiceID] ,s.ServiceStatusID ,[CompanyName],[FirstName]
			  ,[LastName] ,[Address1] ,[Address2] ,[Country] ,[City] ,[Province] ,[ZipCode]
			  ,[Phone],[PrimaryDomainName] ,[EmailAddress] ,Quantity
			  ,[CreatedOnUtc] ,[CreatedBy] ,[ProvisionedOnUtc] ,[ProvisionedBy],
			   st.Name as Office365ServiceStatusName, s.ExpiresOnUtc
	    FROM CTE_OfficeServices s		
		INNER JOIN dbo.ServiceStatuses st ON st.ServiceStatusID = s.ServiceStatusID
		WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))
  
END


