USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetAllOffice365Items]    Script Date: 22/12/2016 10:17:44 ******/
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'GetAllOffice365Items') AND type in (N'P', N'PC'))
BEGIN
	DROP PROCEDURE GetAllOffice365Items
END
GO