USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[GetOffice365Services]    Script Date: 22/12/2016 10:28:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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
	
		DECLARE @OrderList TABLE ( OrderID VARCHAR(50) )
		DECLARE @LoginList TABLE ( LoginID VARCHAR(50) )
		DECLARE @TempTable TABLE
		(
			RowNumber INT,
			ServiceID INT,
			ServiceStatusID INT,
			CompanyID INT,
			ClassOfServiceID INT,
			OrderId INT,
			LoginID INT,
			DomainConfigurationTypeID INT,
			PrimaryDomainName VARCHAR(100),
			Quantity INT,
			CreatedOnUtc DATETIME,
			CreatedBy VARCHAR(64),
			ProvisionedOnUtc DATETIME,
			ProvisionedBy VARCHAR(64),
			ExpiresOnUtc DATETIME,
			UserNameMicrosoft VARCHAR(150)
		)
		
		INSERT INTO @OrderList SELECT CAST(Item AS INT) FROM fn_SplitString(@IdOrderList, ',')
		INSERT INTO @LoginList SELECT CAST(Item AS INT) FROM fn_SplitString(@LoginIdList, ',')
		
		INSERT INTO @TempTable
		SELECT 	ROW_NUMBER() OVER ( ORDER BY S.CreatedOnUtc DESC) AS RowNum,
				o.ServiceID,
				S.ServiceStatusID,
				S.CompanyID,
				ClassOfServiceID,
				S.OrderId,
				S.LoginID,
				o.DomainConfigurationTypeID,
				PrimaryDomainName,
				S.Quantity,
				S.CreatedOnUtc,
				CreatedBy,
				ProvisionedOnUtc,
				ProvisionedBy,
				S.ExpiresOnUtc,
				o.UserNameMicrosoft
	    FROM Office365Services o
	    INNER JOIN Services S on o.ServiceID = S.ServiceID
		WHERE 
			(@ServiceID IS NULL OR o.ServiceID = @ServiceID)
			AND
			(@OrderID IS NULL OR s.OrderID = @OrderID)
			AND 
			(@IdOrderList IS NULL OR EXISTS(SELECT * FROM @OrderList ol WHERE ol.OrderID = s.OrderID))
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
			(@CreatedOnUtc_FROM IS NULL OR S.CreatedOnUtc >= @CreatedOnUtc_FROM)
			AND
			(@CreatedOnUtc_TO IS NULL OR S.CreatedOnUtc <= @CreatedOnUtc_TO)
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
			(@LoginIdList IS NULL OR EXISTS(SELECT * FROM @LoginList ll WHERE ll.LoginID = s.LoginID))
		ORDER BY S.CreatedOnUtc DESC

			
		SET @TotRec = (SELECT COUNT(ServiceID) FROM @TempTable)
		SELECT  ServiceID
				,s.ServiceStatusID
				,s.CompanyID
				,PrimaryDomainName
				,Quantity
				,CreatedOnUtc
				,CreatedBy
				,ProvisionedOnUtc
				,ProvisionedBy
				,ClassOfServiceID
				,s.OrderId
				,st.Name as Office365ServiceStatusName
				,s.ExpiresOnUtc
				,s.UserNameMicrosoft
				,s.LoginID
				,s.DomainConfigurationTypeID
	    FROM @TempTable s		
		INNER JOIN ServiceStatuses st ON st.ServiceStatusID = s.ServiceStatusID
		WHERE (@CurrentPage is null or (RowNumber>=((@CurrentPage)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNumber<=((@CurrentPage+1)*@PageSize)))		
  
END
