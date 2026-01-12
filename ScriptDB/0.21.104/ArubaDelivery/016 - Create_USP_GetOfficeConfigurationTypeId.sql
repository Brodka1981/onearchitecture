USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure USP_GetOfficeConfigurationTypeID   Script Date: 13/01/2017 10:10:32 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_GetOfficeConfigurationTypeID')
   EXEC('CREATE PROCEDURE USP_GetOfficeConfigurationTypeID AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_GetOfficeConfigurationTypeID
	@Code VARCHAR(50)
AS
BEGIN

	SELECT ID FROM Office365DomainConfigurationTypes WHERE Code = @Code
	
END
