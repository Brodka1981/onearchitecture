USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'USP_InsertServiceNote')
	DROP PROCEDURE [dbo].[USP_InsertServiceNote]
GO

CREATE PROCEDURE [dbo].[USP_InsertServiceNote]
	@ServiceID INT,
	@Text NVARCHAR(MAX),
	@Operator NVARCHAR(50),
    @Priority INT = NULL
AS
BEGIN

    INSERT INTO ServiceNotes (ServiceID, Text, Operator, [Priority])
	VALUES (@ServiceID, @Text, @Operator, ISNULL(@Priority, 0))
 
END