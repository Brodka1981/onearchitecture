USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'DeleteFiberServiceIdentityDocumentSelfVerifications')
    DROP PROCEDURE [dbo].[DeleteFiberServiceIdentityDocumentSelfVerifications]
GO

CREATE PROCEDURE [dbo].[DeleteFiberServiceIdentityDocumentSelfVerifications]
(
    @VerificationRequestedBeforeUtc DATETIME,
    @DeletedCount INT OUTPUT
)
AS
BEGIN

    DELETE
    FROM FiberServiceIdentityDocumentSelfVerifications
    WHERE VerificationRequestedOnUtc < @VerificationRequestedBeforeUtc

    SET @DeletedCount = @@ROWCOUNT

END
