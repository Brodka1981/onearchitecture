USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceIdentityDocumentSelfVerifications')
BEGIN

    CREATE TABLE FiberServiceIdentityDocumentSelfVerifications
    (
        SessionId VARCHAR(50) COLLATE Latin1_General_CS_AS NOT NULL,
        LoginId INT NOT NULL,
        [Login] VARCHAR(50) NOT NULL,
        DocumentTypeId INT NOT NULL,
        DocumentNumber NVARCHAR(MAX) NOT NULL,
        IssueDate NVARCHAR(MAX) NOT NULL,
        ExpirationDate DATETIME NOT NULL,
        FirstName NVARCHAR(MAX) NOT NULL,
        LastName NVARCHAR(MAX) NOT NULL,
        PhoneNumber NVARCHAR(MAX) NOT NULL,
        VerificationId VARCHAR(255) NOT NULL,
        VerificationAttempt INT NOT NULL,
        VerificationRequestedOnUtc DATETIME NOT NULL,
        IsVerified BIT NOT NULL,
        VerifiedOnUtc DATETIME,
        OtpAuthRequestId VARCHAR(255)
    CONSTRAINT PK_FiberServiceIdentityDocumentSelfVerifications PRIMARY KEY CLUSTERED (SessionId, LoginId)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceIdentityDocumentSelfVerifications') AND [name] = 'FK_FiberServiceIdentityDocumentSelfVerifications_FiberServiceIdentityDocumentTypes')
BEGIN
    ALTER TABLE FiberServiceIdentityDocumentSelfVerifications WITH CHECK ADD CONSTRAINT FK_FiberServiceIdentityDocumentSelfVerifications_FiberServiceIdentityDocumentTypes FOREIGN KEY(DocumentTypeId)
    REFERENCES FiberServiceIdentityDocumentTypes(DocumentTypeId)

    ALTER TABLE FiberServiceIdentityDocumentSelfVerifications CHECK CONSTRAINT FK_FiberServiceIdentityDocumentSelfVerifications_FiberServiceIdentityDocumentTypes
END
