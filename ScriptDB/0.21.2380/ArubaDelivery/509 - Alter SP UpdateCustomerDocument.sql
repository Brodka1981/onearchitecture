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
    @CustomerDocumentId INT,
    @StatusId INT,
    @DocumentTypeId INT,
    @Name NVARCHAR(255),
    @Surname NVARCHAR(255),
    @IdentityDocumentNumber NVARCHAR(150),
    @IssuingBody NVARCHAR(255),
    @IssueDate NVARCHAR(150),
    @ExpirationDateOnUtc DATETIME,
    @UploadIPAddress NVARCHAR(150),
    @ModifiedOnUtc DATETIME = NULL
)
AS
BEGIN
    SET @ModifiedOnUtc = ISNULL(@ModifiedOnUtc, GETUTCDATE());
    UPDATE ServiceCustomerDocuments SET
        ServiceCustomerDocumentStatusId = @StatusId,
        ServiceCustomerDocumentTypeId = @DocumentTypeId,
        [Name] = @Name,
        Surname = @Surname,
        IdentityDocumentNumber = @IdentityDocumentNumber,
        IssuingBody = @IssuingBody,
        IssueDate = @IssueDate,
        ExpirationDateOnUtc = @ExpirationDateOnUtc,
        UploadIPAddress = @UploadIPAddress,
        ModifiedOnUtc = @ModifiedOnUtc
    WHERE
        ServiceCustomerDocumentId = @CustomerDocumentId
END
