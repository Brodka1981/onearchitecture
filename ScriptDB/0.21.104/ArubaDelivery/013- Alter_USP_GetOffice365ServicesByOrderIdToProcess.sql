USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[USP_GetOffice365ServicesByOrderIdToProcess]    Script Date: 22/12/2016 10:47:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE USP_GetOffice365ServicesByOrderIdToProcess
	@IdOrderList VarChar(Max),
	@CurrentPage int,
	@PageSize int,
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	
		DECLARE @OrderList TABLE (OrderID INT) 
		INSERT INTO @OrderList SELECT CAST(Item AS INT) AS OrderID FROM fn_SplitString(@IdOrderList, ',') 

		SELECT @TotRec = COUNT(o.ServiceID)
	    FROM Office365Services o
	    Inner join Services S on o.ServiceID = S.ServiceID
		INNER JOIN ServiceOrdersToProcess sp ON sp.ServiceId = s.ServiceID
		WHERE
		(
			@IdOrderList IS NULL 
			OR
			EXISTS
			(
				SELECT sp.OrderID
				FROM @OrderList ol
				WHERE ol.OrderID = sp.OrderID
			)
		)

----------------------------------------------------------------------------------------------------

	   ;WITH CTE_OfficeServices AS (
		   SELECT o.ServiceID
					,S.ServiceStatusID
					,S.CompanyID
					,PrimaryDomainName
					,S.Quantity
					,S.CreatedOnUtc
					,CreatedBy
					,ProvisionedOnUtc
					,ProvisionedBy
					,S.ExpiresOnUtc
					,o.UserNameMicrosoft
					,ClassOfServiceID
					,s.OrderId
					,s.LoginID
					,o.DomainConfigurationTypeID
					,ROW_NUMBER() OVER ( ORDER BY o.ServiceID ASC) AS RowNum
			FROM Office365Services o
			INNER JOIN Services S on o.ServiceID = S.ServiceID
			INNER JOIN ServiceOrdersToProcess sp ON sp.ServiceId = s.ServiceID
			WHERE
			(
				@IdOrderList IS NULL 
				OR
				EXISTS
				(
					SELECT sp.OrderID
					FROM @OrderList ol
					WHERE ol.OrderID = sp.OrderID
				)
			)
		)

		SELECT 	ServiceID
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
	    FROM CTE_OfficeServices s		
		INNER JOIN ServiceStatuses st ON st.ServiceStatusID = s.ServiceStatusID
		WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))
		ORDER BY CreatedOnUtc
  
	
END