SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetServiceContractNotes')
    DROP PROCEDURE dbo.[GetServiceContractNotes]
GO

CREATE PROCEDURE [dbo].[GetServiceContractNotes]	
	@ContractCode varchar(64)	
AS
BEGIN	
	
	 SELECT notes.Text,notes.CreatedBy Username,
	        notes.ContractElementID, notes.CreatedOnUtc InsertedOnUtc 
	   FROM [dbo].[COMM_Contracts] AS C   
	        inner join [dbo].COMM_ContractNotes notes on C.ContractID=notes.ContractID
	  WHERE C.ContractCode = @ContractCode  	    
	    	
END
go

commit
