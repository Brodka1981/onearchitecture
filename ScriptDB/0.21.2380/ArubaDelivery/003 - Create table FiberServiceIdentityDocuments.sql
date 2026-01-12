USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceIdentityDocuments')
BEGIN

    CREATE TABLE FiberServiceIdentityDocuments
    (
        FiberServiceId INT NOT NULL,
        LoginId INT NOT NULL,
        [Login] VARCHAR(50) NOT NULL,
        DocumentTypeId INT NOT NULL,
        DocumentNumber NVARCHAR(MAX) NOT NULL,
        IssueDate NVARCHAR(MAX) NOT NULL,
        ExpirationDate DATETIME NOT NULL,
        FirstName NVARCHAR(MAX) NOT NULL,
        LastName NVARCHAR(MAX) NOT NULL,
        SelfVerifyOnUtc DATETIME NOT NULL,
        SelfVerifyPhoneNumber NVARCHAR(MAX) NOT NULL
    CONSTRAINT PK_FiberServiceIdentityDocuments PRIMARY KEY CLUSTERED (FiberServiceId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceIdentityDocuments') AND [name] = 'FK_FiberServiceIdentityDocuments_FiberServices')
BEGIN
    ALTER TABLE FiberServiceIdentityDocuments WITH CHECK ADD CONSTRAINT FK_FiberServiceIdentityDocuments_FiberServices FOREIGN KEY(FiberServiceId)
    REFERENCES FiberServices(ServiceId)

    ALTER TABLE FiberServiceIdentityDocuments CHECK CONSTRAINT FK_FiberServiceIdentityDocuments_FiberServices
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceIdentityDocuments') AND [name] = 'FK_FiberServiceIdentityDocuments_FiberServiceIdentityDocumentTypes')
BEGIN
    ALTER TABLE FiberServiceIdentityDocuments WITH CHECK ADD CONSTRAINT FK_FiberServiceIdentityDocuments_FiberServiceIdentityDocumentTypes FOREIGN KEY(DocumentTypeId)
    REFERENCES FiberServiceIdentityDocumentTypes(DocumentTypeId)

    ALTER TABLE FiberServiceIdentityDocuments CHECK CONSTRAINT FK_FiberServiceIdentityDocuments_FiberServiceIdentityDocumentTypes
END
