USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[ChangeSslCertificateServiceStatus]    Script Date: 03/26/2015 15:41:18 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ChangeOffice365ServiceEmailAddress')
	DROP PROCEDURE dbo.[ChangeOffice365ServiceEmailAddress]
GO

CREATE PROCEDURE [dbo].[ChangeOffice365ServiceEmailAddress]
	@ServiceID INT,
	@EmailAddress VARCHAR(255)	
AS
BEGIN
	
	UPDATE [dbo].[Office365Services] 
	SET 
	EmailAddress = @EmailAddress
	WHERE ServiceID = @ServiceID
	
END

GO


