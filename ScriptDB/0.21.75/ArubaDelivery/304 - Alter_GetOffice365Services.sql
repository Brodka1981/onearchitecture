USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[GetOffice365Services]    Script Date: 19/10/2016 10:30:40 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOffice365Services')
   EXEC('CREATE PROCEDURE GetOffice365Services AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE GetOffice365Services
	@ServiceID Int,
	@Office365ServiceStatusID int,
	@CompanyID Int,
	@PrimaryDomainName varchar(100),
	@Quantity int,
	@CreatedOnUtc_FROM datetime,
	@CreatedOnUtc_TO datetime,
	@CreatedBy varchar(64),
	@ProvisionedOnUtc_FROM datetime,
	@ProvisionedOnUtc_TO datetime,
	@ProvisionedBy varchar(64),
	@LoginID int,
	@CustomerID int,--ID Anagrafica
	@ExpireOnUtc_FROM datetime,
	@ExpireOnUtc_TO datetime,
	@OrderID int,
	@ClassOfServiceID INT,
	@IdOrderList VarChar(Max),
	@LoginIdList varchar(max),
	@CurrentPage int,
	@PageSize int,
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	
		DECLARE @OrderList TABLE (OrderID VARCHAR(50)) 
		INSERT INTO @OrderList SELECT * FROM dbo.fn_SplitString(@IdOrderList, ',') 

		SELECT @TotRec = COUNT(o.[ServiceID])		
	    FROM Office365Services o
	    Inner join dbo.Services S on o.ServiceID = S.ServiceID
		WHERE 
			(@ServiceID IS NULL OR o.ServiceID = @ServiceID)
			AND
			(@OrderID IS NULL OR s.OrderID = @OrderID)
			AND 
			(@IdOrderList IS NULL OR EXISTS(SELECT ol.OrderID FROM @OrderList ol WHERE CAST(ol.OrderID AS INT) = s.OrderID) )
			AND
			(@ClassOfServiceID IS NULL OR s.ClassOfServiceID = @ClassOfServiceID)
			AND
			(@Office365ServiceStatusID IS NULL OR s.ServiceStatusID = @Office365ServiceStatusID)
			AND
			(@CompanyID IS NULL OR s.CompanyID = @CompanyID)
			AND
			(@PrimaryDomainName IS NULL OR o.PrimaryDomainName LIKE '%' + @PrimaryDomainName + '%')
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
			(@LoginID IS NULL OR s.LoginID = @LoginID)
			AND
			(@CustomerID IS NULL OR s.CustomerID = @CustomerID)
			AND
			(@LoginIdList IS NULL OR s.LoginID in (SELECT Item FROM dbo.fn_SplitString(@LoginIdList, ',')) )
----------------------------------------------------------------------------------------------------

	   ;WITH CTE_OfficeServices AS (
	   SELECT o.[ServiceID] ,s.ServiceStatusID ,s.[CompanyID], [PrimaryDomainName],S.Quantity
			  ,[CreatedOnUtc] ,[CreatedBy] ,[ProvisionedOnUtc] ,[ProvisionedBy],S.ExpiresOnUtc,
			  o.UserNameMicrosoft, [ClassOfServiceID], s.OrderId, s.LoginID,
			  ROW_NUMBER() OVER ( ORDER BY o.ServiceID ASC) AS RowNum
	    FROM Office365Services o
	    Inner join dbo.Services S on o.ServiceID = S.ServiceID
		WHERE 
				(@ServiceID IS NULL OR o.ServiceID = @ServiceID)
				AND
				(@OrderID IS NULL OR s.OrderID = @OrderID)
				AND 
				(@IdOrderList IS NULL OR EXISTS(SELECT ol.OrderID FROM @OrderList ol WHERE CAST(ol.OrderID AS INT) = s.OrderID) )
				AND
				(@ClassOfServiceID IS NULL OR s.ClassOfServiceID = @ClassOfServiceID)
				AND
				(@Office365ServiceStatusID IS NULL OR s.ServiceStatusID = @Office365ServiceStatusID)
				AND
				(@CompanyID IS NULL OR s.CompanyID = @CompanyID)
				AND
				(@PrimaryDomainName IS NULL OR o.PrimaryDomainName LIKE '%' + @PrimaryDomainName + '%')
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
				(@LoginID IS NULL OR s.LoginID = @LoginID)
				AND
				(@CustomerID IS NULL OR s.CustomerID = @CustomerID)
				AND
				(@LoginIdList IS NULL OR s.LoginID in (SELECT Item FROM dbo.fn_SplitString(@LoginIdList, ',')) )
			)			

		SELECT [ServiceID] ,s.ServiceStatusID ,s.CompanyID,[PrimaryDomainName], Quantity
			  ,[CreatedOnUtc] ,[CreatedBy] ,[ProvisionedOnUtc] ,[ProvisionedBy], [ClassOfServiceID], s.OrderId,
			   st.Name as Office365ServiceStatusName, s.ExpiresOnUtc, s.UserNameMicrosoft, s.LoginID
	    FROM CTE_OfficeServices s		
		INNER JOIN dbo.ServiceStatuses st ON st.ServiceStatusID = s.ServiceStatusID
		WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))
		ORDER BY CreatedOnUtc
  
END

