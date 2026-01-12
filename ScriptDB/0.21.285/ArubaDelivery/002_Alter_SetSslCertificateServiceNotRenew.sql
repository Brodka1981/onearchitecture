USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[SetSslCertificateServiceNotRenew]    Script Date: 31/01/2018 14:59:50 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE SetSslCertificateServiceNotRenew
	@ServiceID INT,
	@NotRenew BIT
AS
BEGIN

	 UPDATE SslCertificateServices
	 SET SslCertificateServices.NotRenew = @NotRenew
	 WHERE SslCertificateServices.ServiceID = @ServiceID
	
END
