USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceIdentityDocumentSelfVerificationOtpAuthRequest')
    DROP PROCEDURE [dbo].[SetFiberServiceIdentityDocumentSelfVerificationOtpAuthRequest]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceIdentityDocumentSelfVerificationOtpAuthRequest]
(
    @SessionId VARCHAR(50),
    @LoginId INT,
    @VerificationId VARCHAR(255),
    @OtpAuthRequestId VARCHAR(255),
    @Result INT OUTPUT
)
AS
BEGIN

    UPDATE FiberServiceIdentityDocumentSelfVerifications
    SET OtpAuthRequestId = @OtpAuthRequestId
    WHERE SessionId = (@SessionId COLLATE Latin1_General_CS_AS) AND LoginId = @LoginId AND VerificationId = @VerificationId

    SET @Result = @@ROWCOUNT

END
