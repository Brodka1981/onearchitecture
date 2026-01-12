use ArubaDelivery
go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateNewService')
	DROP PROCEDURE dbo.[CreateNewService]
GO


CREATE PROCEDURE [dbo].[CreateNewService]
	@ServiceID INT OUTPUT,
	@ParentServiceID INT,
	@CompanyID INT,
	@CompanyCode varchar(64),
	@CustomerID INT,	
	@ProvisioningTypeID INT,
	@ArticleID INT,
	@Quantity INT,
	@ServiceStatusID INT,
	@OrderID  INT	
AS
BEGIN

	Declare @ClassOfServiceID INT
	Select @ClassOfServiceID = (Select Top(1) [ClassOfServiceId]
								From [dbo].[ClassOfServiceMappings] 
								Where CompanyId = @CompanyID and [TechnorailArticleId] = @ArticleID)


	INSERT INTO [dbo].[Services] (ParentServiceID,CompanyID,CustomerID ,ProvisioningTypeID,ClassOfServiceID,Quantity,	ServiceStatusID,OrderID)
	values (@ParentServiceID,@CompanyID,@CustomerID,@ProvisioningTypeID,@ClassOfServiceID,@Quantity,@ServiceStatusID,@OrderID)	

	SET @ServiceID = SCOPE_IDENTITY()
END