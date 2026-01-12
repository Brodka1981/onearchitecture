SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'HistoricizeContract')
    DROP PROCEDURE dbo.[HistoricizeContract]
GO

CREATE PROCEDURE [dbo].HistoricizeContract
	@ContractID int 	
AS
	BEGIN
		declare @ContractHistoryID int

		-- COPY THE CONTRACT
		INSERT INTO [dbo].[COMM_ContractsHistory]
				   ([ContractID]
				   ,[CustomerSubjectID]
				   ,[SupplierSubjectID]
				   ,[SupplierBrandID]
				   ,[Description]
				   ,[MainCategoryID]
				   ,[StatusID]
				   ,[ActivatedOnUtc]
				   ,[ExpiresOnUtc]
				   ,[DeactivatedOnUtc]
				   ,[ContractCode]
				   ,[Version])
		SELECT [ContractID]
			  ,[CustomerSubjectID]
			  ,[SupplierSubjectID]
			  ,[SupplierBrandID]
			  ,[Description]
			  ,[MainCategoryID]
			  ,[StatusID]
			  ,[ActivatedOnUtc]
			  ,[ExpiresOnUtc]
			  ,[DeactivatedOnUtc]
			  ,[ContractCode]
			  ,[Version]
		FROM [dbo].[COMM_Contracts] where ContractID = @ContractID

		set @ContractHistoryID = @@identity
	
		-- COPY THE ELEMENTS
		INSERT INTO [dbo].[COMM_ContractElementsHistory]
           ([ContractHistoryID]
		   ,[ContractElementID]
           ,[ContractID]
           ,[StatusID]
           ,[ActivatedOnUtc]
           ,[ExpiresOnUtc]
           ,[DeactivatedOnUtc]
           ,[ProductID]
           ,[Quantity]
           ,[ParentContractElementID]
           ,[Description]
           ,[ProductVariantID])
    
		SELECT @ContractHistoryID as ContractHistoryID
			  ,[ContractElementID]
			  ,[ContractID]
			  ,[StatusID]
			  ,[ActivatedOnUtc]
			  ,[ExpiresOnUtc]
			  ,[DeactivatedOnUtc]
			  ,[ProductID]
			  ,[Quantity]
			  ,[ParentContractElementID]
			  ,[Description]
			  ,[ProductVariantID]
		FROM [dbo].[COMM_ContractElements]  where ContractID = @ContractID

		-- COPY THE SERVICES

		INSERT INTO [dbo].[COMM_ContractElementsServicesHistory]
			([ContractHistoryID]
			,[ContractElementID]
			,[ServiceID])
		SELECT @ContractHistoryID as ContractHistoryID
			,[ContractElementID]
			,[ServiceID]
			FROM [dbo].[COMM_ContractElementsServices]
		where [ContractElementID] in (SELECT [ContractElementID] from [COMM_ContractElements] where ContractID = @ContractID)


		-- UPDATE ORIGINAL CONTRACT VERSION
		update [COMM_Contracts] set [Version] = [Version] +1 where ContractID = @ContractID
	END


GO
COMMIT
GO
