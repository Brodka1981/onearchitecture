USE [ArubaDelivery]
GO

/****** Object:  Table [dbo].[Office365DomainConfigurationTypes]    Script Date: 26/07/2016 11:20:04 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

DECLARE @Code NVARCHAR(50)
DECLARE @Description NVARCHAR(MAX)

SET @Code = 'THIRD_LEVEL_ARUBA'
SET @Description = 'Third level Aruba (arubaoffice.it or aruba365.it)'
IF NOT EXISTS (SELECT * FROM Office365DomainConfigurationTypes WHERE Code = @Code AND Description = @Description)
	BEGIN
		INSERT INTO Office365DomainConfigurationTypes (Code, Description)
		VALUES (@Code, @Description)
	END
	
	
SET @Code = 'SECOND_LEVEL_CUSTOM'
SET @Description = 'Aruba owned second level domain configured with internal DNS'
IF NOT EXISTS (SELECT * FROM Office365DomainConfigurationTypes WHERE Code = @Code AND Description = @Description)
	BEGIN
		INSERT INTO Office365DomainConfigurationTypes (Code, Description)
		VALUES (@Code, @Description)
	END
	
	
SET @Code = 'SECOND_LEVEL_CUSTOM_EXTERNAL_DNS'
SET @Description = 'Aruba owned second level domain configured with external DNS or Domain not owned by Aruba'
IF NOT EXISTS (SELECT * FROM Office365DomainConfigurationTypes WHERE Code = @Code AND Description = @Description)
	BEGIN
		INSERT INTO Office365DomainConfigurationTypes (Code, Description)
		VALUES (@Code, @Description)
	END
	
	
