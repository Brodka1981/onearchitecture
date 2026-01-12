SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertContractAsActive')
    DROP PROCEDURE dbo.[InsertContractAsActive]
GO


CREATE PROCEDURE [dbo].[InsertContractAsActive]
	@OrderCode varchar(64),
	@ElementNumber int -- 1

AS
BEGIN
	DECLARE @contractID int


	declare @CompanyId int
	declare @BrandId int
	declare @ContractCode varchar(64)
	select @CompanyID=SellerSubjectID,@BrandId=SellerBrandID from COMM_Orders where OrderCode = @OrderCode 
	exec GetNextNumber @CompanyId,@BrandId,'CONTRACTS',@ReturnCode = @ContractCode output


	-- Create Contract and ContractElements in ToBeActivated state (1)
	INSERT INTO [dbo].[COMM_Contracts]
           ([CustomerSubjectID]
           ,[SupplierSubjectID]
           ,[SupplierBrandID]
           ,[Description]
           ,[MainCategoryID]
           ,[StatusID]
           ,[ActivatedOnUtc]
           ,[ExpiresOnUtc]
           ,[DeactivatedOnUtc],ContractCode
           ,[IsProcessing])
	SELECT o.PurchaserSubjectID, o.SellerSubjectID, o.SellerBrandID, o.Description, o.MainCategoryID, 1, null ,null, null, @ContractCode,
	       1 IsProcessing
	FROM [dbo].[COMM_Orders] o
	JOIN [dbo].[COMM_OrderElements] AS oe ON oe.OrderID = o.OrderID
	WHERE o.OrderCode = @OrderCode AND oe.ElementNumber = @ElementNumber
	
	SET @contractID = SCOPE_IDENTITY();
	
	-- Insert a row in ContractOrder associating the new contract and the order
	INSERT INTO [dbo].[COMM_ContractsOrders]
	VALUES (@contractID, (select OrderId from COMM_Orders where OrderCode = @OrderCode))
	
	SELECT @contractID

END
go

COMMIT
