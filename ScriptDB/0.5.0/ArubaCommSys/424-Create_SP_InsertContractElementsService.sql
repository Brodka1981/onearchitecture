SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertContractElementsService')
    DROP PROCEDURE dbo.[InsertContractElementsService]
GO

CREATE PROCEDURE [dbo].[InsertContractElementsService]
	@ContractElementID INT,	
	@ServiceID INT
AS
BEGIN
	INSERT INTO [dbo].[COMM_ContractElementsServices]
	VALUES (@ContractElementID, @ServiceID)
END




GO
COMMIT
GO
