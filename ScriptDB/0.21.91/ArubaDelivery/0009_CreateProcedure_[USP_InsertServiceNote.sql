USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_InsertServiceNote]    Script Date: 06/12/2016 15:19:26 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[USP_InsertServiceNote]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[USP_InsertServiceNote] AS' 
END
GO


ALTER PROCEDURE [dbo].[USP_InsertServiceNote]
	@ServiceID INT,
	@Text NVARCHAR(MAX),
	@Operator NVARCHAR(50)
AS
BEGIN
	  
	INSERT INTO ServiceNotes (ServiceID, Text, Operator)
	VALUES (@ServiceID, @Text, @Operator)
 
END

GO


