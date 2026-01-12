USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceIdentityDocumentSelfVerification')
    DROP PROCEDURE [dbo].[GetFiberServiceIdentityDocumentSelfVerification]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceIdentityDocumentSelfVerification]
(
    @SessionId VARCHAR(50),
    @LoginId INT
)
AS
BEGIN

    SELECT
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
    FROM FiberServiceIdentityDocumentSelfVerifications
    WHERE SessionId = (@SessionId COLLATE Latin1_General_CS_AS) AND LoginId = @LoginId

END
