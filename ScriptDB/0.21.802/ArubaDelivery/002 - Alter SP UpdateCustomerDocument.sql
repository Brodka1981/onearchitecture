USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateCustomerDocument')
    DROP PROCEDURE [dbo].[UpdateCustomerDocument]
GO

CREATE PROCEDURE [dbo].[UpdateCustomerDocument]
(
    @ServiceCustomerDocumentId INT,    
	@StatusId INT,
    @IdentityDocumentNumber NVARCHAR(150),
	@Name NVARCHAR(100),
	@Surname NVARCHAR(255),
	@IssuingBody NVARCHAR(255),
	@IssueDate NVARCHAR(150),
	@ExpirationDateOnUtc DATETIME,
	@UploadIPAddress NVARCHAR(150)		
)
AS
BEGIN

    UPDATE ServiceCustomerDocuments
	SET
	 	 ServiceCustomerDocumentStatusId = @StatusId,
         IdentityDocumentNumber = @IdentityDocumentNumber,
		 Name = @Name,
		 Surname = @Surname,
		 IssuingBody = @IssuingBody,
		 IssueDate = @IssueDate,
		 ExpirationDateOnUtc = @ExpirationDateOnUtc,
		 UploadIPAddress = @UploadIPAddress		
	WHERE ServiceCustomerDocumentId = @ServiceCustomerDocumentId

END