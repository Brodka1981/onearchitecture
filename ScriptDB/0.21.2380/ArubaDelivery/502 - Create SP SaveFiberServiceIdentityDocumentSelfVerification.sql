USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SaveFiberServiceIdentityDocumentSelfVerification')
    DROP PROCEDURE [dbo].[SaveFiberServiceIdentityDocumentSelfVerification]
GO

CREATE PROCEDURE [dbo].[SaveFiberServiceIdentityDocumentSelfVerification]
(
    @SessionId VARCHAR(50),
    @LoginId INT,
    @Login VARCHAR(50),
    @DocumentTypeId INT,
    @DocumentNumber NVARCHAR(MAX),
    @IssueDate NVARCHAR(MAX),
    @ExpirationDate DATETIME,
    @FirstName NVARCHAR(MAX),
    @LastName NVARCHAR(MAX),
    @PhoneNumber NVARCHAR(MAX),
    @VerificationId VARCHAR(255),
    @VerificationRequestedOnUtc DATETIME,
    @VerificationAttempt INT OUTPUT
)
AS
BEGIN

    UPDATE FiberServiceIdentityDocumentSelfVerifications
    SET [Login] = @Login,
        DocumentTypeId = @DocumentTypeId,
        DocumentNumber = @DocumentNumber,
        IssueDate = @IssueDate,
        ExpirationDate = @ExpirationDate,
        FirstName = @FirstName,
        LastName = @LastName,
        PhoneNumber = @PhoneNumber,
        VerificationId = @VerificationId,
        @VerificationAttempt = VerificationAttempt = VerificationAttempt + 1,
        VerificationRequestedOnUtc = @VerificationRequestedOnUtc,
        IsVerified = 0,
        VerifiedOnUtc = NULL,
        OtpAuthRequestId = NULL
    WHERE SessionId = (@SessionId COLLATE Latin1_General_CS_AS) AND LoginId = @LoginId

    IF @@ROWCOUNT = 0
    BEGIN

        SET @VerificationAttempt = 1

        INSERT INTO FiberServiceIdentityDocumentSelfVerifications (
            SessionId,
            LoginId,
            [Login],
            DocumentTypeId,
            DocumentNumber,
            IssueDate,
            ExpirationDate,
            FirstName,
            LastName,
            PhoneNumber,
            VerificationId,
            VerificationAttempt,
            VerificationRequestedOnUtc,
            IsVerified,
            VerifiedOnUtc,
            OtpAuthRequestId
        )
        VALUES (
            @SessionId,
            @LoginId,
            @Login,
            @DocumentTypeId,
            @DocumentNumber,
            @IssueDate,
            @ExpirationDate,
            @FirstName,
            @LastName,
            @PhoneNumber,
            @VerificationId,
            @VerificationAttempt,
            @VerificationRequestedOnUtc,
            0,
            NULL,
            NULL
        )

    END

END
