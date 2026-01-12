USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[SetSslCertificateToRevokeStatus]    Script Date: 16/11/2016 15:18:18 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SetSslCertificateToRevokeStatus]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[SetSslCertificateToRevokeStatus] AS' 
END
GO



ALTER PROCEDURE [dbo].[SetSslCertificateToRevokeStatus]
@ServiceId int,
@Status int
AS

UPDATE [dbo].[SslCertificateToRevoke]
SET [SslCertificateServiceStatusID] = @Status
WHERE [ServiceId_Uninstalling] = @ServiceId
GO


