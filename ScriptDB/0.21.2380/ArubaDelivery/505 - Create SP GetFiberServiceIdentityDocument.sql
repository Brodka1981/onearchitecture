USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceIdentityDocument')
    DROP PROCEDURE [dbo].[GetFiberServiceIdentityDocument]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceIdentityDocument]
(
    @ServiceId INT
)
AS
BEGIN

    SELECT
        DocumentTypeId,
        DocumentNumber,
        IssueDate,
        ExpirationDate,
        FirstName,
        LastName,
        SelfVerifyOnUtc,
        SelfVerifyPhoneNumber
    FROM FiberServiceIdentityDocuments
    WHERE FiberServiceId = @ServiceId

END
