USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceIdentityDocumentSelfVerificationCompleted')
    DROP PROCEDURE [dbo].[SetFiberServiceIdentityDocumentSelfVerificationCompleted]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceIdentityDocumentSelfVerificationCompleted]
(
    @SessionId VARCHAR(50),
    @LoginId INT,
    @VerificationId VARCHAR(255),
    @VerifiedOnUtc DATETIME,
    @Result INT OUTPUT
)
AS
BEGIN

    UPDATE FiberServiceIdentityDocumentSelfVerifications
    SET IsVerified = 1,
        VerifiedOnUtc = @VerifiedOnUtc
    WHERE SessionId = (@SessionId COLLATE Latin1_General_CS_AS) AND LoginId = @LoginId AND VerificationId = @VerificationId

    SET @Result = @@ROWCOUNT

END
