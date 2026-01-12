SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertServiceContractNoteAdmin')
    DROP PROCEDURE dbo.[InsertServiceContractNoteAdmin]
GO

CREATE PROCEDURE [dbo].[InsertServiceContractNoteAdmin]
	@CompanyCode varchar(64),
	@ContractCode varchar(64),
	@ContractElementID int, 
	@Text nvarchar(1024), 
	@CreatedBy varchar(64)
AS

BEGIN
	SET NOCOUNT ON
	
	declare @CompanyID int
	declare @ContractID int

	SELECT	@CompanyID = SubjectID FROM CUST_Subjects 
	WHERE	SubjectCode = @CompanyCode	
	
	SELECT	@ContractID = ContractId FROM COMM_Contracts
	WHERE	ContractCode = @ContractCode and SupplierSubjectID = @CompanyID
	
	INSERT INTO [ArubaCommSys].[dbo].[COMM_ContractNotes]
           ([ContractID]
           ,[ContractElementID]
           ,[Text]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUct]
           ,[ModifiedBy])
     VALUES
           (@ContractID
           ,@ContractElementID
           ,@Text
           ,GETUTCDATE()
           ,@CreatedBy
           ,GETUTCDATE()
           ,@CreatedBy)
END


GO
COMMIT
GO