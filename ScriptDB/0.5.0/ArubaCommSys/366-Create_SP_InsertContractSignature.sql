SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertContractSignature')
    DROP PROCEDURE dbo.[InsertContractSignature]
GO

CREATE PROCEDURE [dbo].[InsertContractSignature]
        @ContractCode varchar(64),
        @CustomerCode varchar(64),
        @OrderCode varchar(64), 
        @SignedOnUtc datetime,
        @IsSigned bit, 
        @SignatureIPAddress varchar(48),
        @SignatureName varchar(256),
        @SignatureEmail varchar(256),
        @Language varchar(2),
        @CreatedOnUtc datetime,
        @CreatedBy varchar(64),
		@ContractSignatureID int OUTPUT
AS
BEGIN

	    declare @ContractID int
        declare @CustomerID int
        declare @OrderID int
        declare @ContractContentID int
        
        
        select @ContractID = ContractID from LEGL_Contracts where ContractCode = @ContractCode
        select @CustomerID = SubjectID from CUST_Subjects where SubjectCode = @CustomerCode
        select @OrderID = OrderID from COMM_Orders where OrderCode = @OrderCode
        select @ContractContentID = ContractContentID from LEGL_ContractContents
									where	ContractID = @ContractID 
									and		Version = (SELECT MAX(Version) from LEGL_ContractContents	where	ContractID = @ContractID and Language = @Language)
									and		Language = @Language
       

		INSERT INTO [dbo].[LEGL_ContractSignatures]
			   ([ContractID]
			   ,[ContractContentID]
			   ,[SubjectID]
			   ,[OrderID]
			   ,[SignedOnUtc]
			   ,[IsSigned]
			   ,[SignatureIPAddress]
			   ,[SignatureName]
			   ,[SignatureEmail]
			   ,[CreatedOnUtc]
			   ,[CreatedBy])
		 VALUES
			   (@ContractID
			   ,@ContractContentID
			   ,@CustomerID
			   ,@OrderID
			   ,@SignedOnUtc
			   ,@IsSigned
			   ,@SignatureIPAddress
			   ,@SignatureName
			   ,@SignatureEmail
			   ,@CreatedOnUtc
			   ,@CreatedBy)
			   
		SET @ContractSignatureID = SCOPE_IDENTITY()
           
END



GO
COMMIT
GO
