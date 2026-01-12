SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetServiceContractDetailsAdmin')
    DROP PROCEDURE dbo.[GetServiceContractDetailsAdmin]
GO

CREATE PROCEDURE [dbo].[GetServiceContractDetailsAdmin]	
	@ContractCode varchar(64),
	@IncludeCancelledContractElements bit
AS
BEGIN		
	
	 SELECT CE.ContractElementID,
	        CAST((CASE WHEN [ParentContractElementID] IS NULL THEN 0 ELSE 1 END) AS BIT) AS IsRoot,
		p.[ProductCode],
		CE.Quantity,
		--CE.Periods,
		--CE.PeriodTypeID,
		CE.Description,	
		CE.StatusID,
		CE.IsProcessing,
		CE.ActivatedOnUtc,
		CE.ExpiresOnUtc
		--CE.IsManuallyProvisioned		
	   FROM [dbo].[COMM_Contracts] AS C   
		inner join [dbo].[COMM_ContractElements] AS CE on CE.ContractID=C.ContractID
		inner join [dbo].COMM_Products p on CE.ProductID=p.ProductID		
	  WHERE C.ContractCode = @ContractCode	    
	    AND (CE.StatusID<>9 or @IncludeCancelledContractElements=1)
	    	
END
go

COMMIT

