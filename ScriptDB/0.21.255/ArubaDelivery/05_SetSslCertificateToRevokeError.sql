USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[SetSslCertificateToRevokeStatus]    Script Date: 15/12/2017 12:41:13 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SetSslCertificateToRevokeError]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[SetSslCertificateToRevokeError] AS' 
END
GO


ALTER PROCEDURE [dbo].[SetSslCertificateToRevokeError]
	@ServiceId int,
	@ErrorMessage varchar(max)
AS
	UPDATE [dbo].[SslCertificateToRevoke]
	SET [ErrorMessage] = @ErrorMessage
	WHERE ServiceId = @ServiceId

GO


