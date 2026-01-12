USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[ProcessOffice365Order]    Script Date: 22/12/2016 10:45:04 ******/
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'ProcessOffice365Order') AND type in (N'P', N'PC'))
BEGIN
	DROP PROCEDURE ProcessOffice365Order
END
GO