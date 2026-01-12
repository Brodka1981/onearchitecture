SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_GetOffice365ServicesByOrderIdToProcess')
   EXEC('DROP PROCEDURE USP_GetOffice365ServicesByOrderIdToProcess')
GO

EXEC('CREATE PROCEDURE USP_GetOffice365ServicesByOrderIdToProcess AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_GetOffice365ServicesByOrderIdToProcess
	@IdOrderList VarChar(Max),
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
		INNER JOIN ServiceOrdersToProcess sp ON sp.ServiceId = s.ServiceID
		WHERE 
			(@IdOrderList IS NULL OR EXISTS(SELECT sp.OrderID FROM @OrderList ol WHERE CAST(ol.OrderID AS INT) = sp.OrderID) )

----------------------------------------------------------------------------------------------------

	   ;WITH CTE_OfficeServices AS (
	   SELECT o.[ServiceID] ,s.ServiceStatusID ,s.[CompanyID], [PrimaryDomainName],S.Quantity
			  ,[CreatedOnUtc] ,[CreatedBy] ,[ProvisionedOnUtc] ,[ProvisionedBy],S.ExpiresOnUtc,
			  o.UserNameMicrosoft, [ClassOfServiceID], s.OrderId, s.LoginID,
			  ROW_NUMBER() OVER ( ORDER BY o.ServiceID ASC) AS RowNum
	    FROM Office365Services o
	    Inner join dbo.Services S on o.ServiceID = S.ServiceID
		INNER JOIN ServiceOrdersToProcess sp ON sp.ServiceId = s.ServiceID
		WHERE 
				(@IdOrderList IS NULL OR EXISTS(SELECT sp.OrderID FROM @OrderList ol WHERE CAST(ol.OrderID AS INT) = sp.OrderID) )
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

GO

COMMIT
GO