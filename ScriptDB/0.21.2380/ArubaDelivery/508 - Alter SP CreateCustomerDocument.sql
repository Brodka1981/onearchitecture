USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateCustomerDocument')
    DROP PROCEDURE [dbo].[CreateCustomerDocument]
GO

CREATE PROCEDURE [dbo].[CreateCustomerDocument]
(
    @StatusId INT,
    @DocumentTypeId INT,
    @LoginId INT,
    @Login VARCHAR(50),
    @Name NVARCHAR(255),
    @Surname NVARCHAR(255),
    @IdentityDocumentNumber NVARCHAR(150),
    @IssuingBody NVARCHAR(255),
    @IssueDate NVARCHAR(150),
    @ExpirationDateOnUtc DATETIME,
    @UploadIPAddress NVARCHAR(150),
    @CreatedOnUtc DATETIME = NULL,
    @CustomerDocumentId INT OUTPUT
)
AS
BEGIN
    SET @CreatedOnUtc = ISNULL(@CreatedOnUtc, GETUTCDATE());

    INSERT INTO ServiceCustomerDocuments (
        ServiceCustomerDocumentStatusId,
        ServiceCustomerDocumentTypeId,
        LoginId,
        [Login],
        [Name],
        Surname,
        IdentityDocumentNumber,
        IssuingBody,
        IssueDate,
        ExpirationDateOnUtc,
        UploadIPAddress,
        CreatedOnUtc
    )
    VALUES (
        @StatusId,
        @DocumentTypeId,
        @LoginId,
        @Login,
        @Name,
        @Surname,
        @IdentityDocumentNumber,
        @IssuingBody,
        @IssueDate,
        @ExpirationDateOnUtc,
        @UploadIPAddress,
        @CreatedOnUtc
    )

    SELECT @CustomerDocumentId = SCOPE_IDENTITY();

END
