USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[ChangeOffice365Note]    Script Date: 04/14/2015 10:24:30 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ChangeOffice365Note')
	DROP PROCEDURE dbo.[ChangeOffice365Note]
GO

CREATE PROCEDURE [dbo].[ChangeOffice365Note]
	@ServiceID INT,
	@Note varchar(500)
AS
BEGIN
	begin tran
	
	UPDATE [dbo].[Office365Services]
	SET Note = IsNull(@Note,Note)
	WHERE ServiceID = @ServiceID
	
	commit
END
GO


