USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberServiceIdentityDocument')
    DROP PROCEDURE [dbo].[CreateFiberServiceIdentityDocument]
GO

CREATE PROCEDURE [dbo].[CreateFiberServiceIdentityDocument]
(
    @FiberServiceId INT,
    @LoginId INT,
    @Login VARCHAR(50),
    @DocumentTypeId INT,
    @DocumentNumber NVARCHAR(MAX),
    @IssueDate NVARCHAR(MAX),
    @ExpirationDate DATETIME,
    @FirstName NVARCHAR(MAX),
    @LastName NVARCHAR(MAX),
    @SelfVerifyOnUtc DATETIME,
    @SelfVerifyPhoneNumber NVARCHAR(MAX)
)
AS
BEGIN

   INSERT INTO FiberServiceIdentityDocuments (
        FiberServiceId,
        LoginId,
        [Login],
        DocumentTypeId,
        DocumentNumber,
        IssueDate,
        ExpirationDate,
        FirstName,
        LastName,
        SelfVerifyOnUtc,
        SelfVerifyPhoneNumber
   )
   VALUES (
        @FiberServiceId,
        @LoginId,
        @Login,
        @DocumentTypeId,
        @DocumentNumber,
        @IssueDate,
        @ExpirationDate,
        @FirstName,
        @LastName,
        @SelfVerifyOnUtc,
        @SelfVerifyPhoneNumber
   )

END
