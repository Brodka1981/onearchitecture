USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[SetSslCertificateToRevokeStatus]    Script Date: 18/12/2017 13:05:27 ******/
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
	@ServiceIdUninstalling int ,
	@Status int
AS

if(@ServiceId = 0 and @ServiceIdUninstalling > 0)
begin
	UPDATE [dbo].[SslCertificateToRevoke]
	SET [SslCertificateServiceStatusID] = @Status
	WHERE [ServiceId_Uninstalling] = @ServiceIdUninstalling
end

if(@ServiceId > 0 and @ServiceIdUninstalling = 0)
begin
	UPDATE [dbo].[SslCertificateToRevoke]
	SET [SslCertificateServiceStatusID] = @Status
	WHERE ServiceId = @ServiceId
end
GO


