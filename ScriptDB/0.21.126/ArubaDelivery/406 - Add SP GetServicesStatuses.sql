USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'GetServicesStatuses') AND type IN (N'P')) 
BEGIN
	DROP PROCEDURE [dbo].[GetServicesStatuses]
END
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[GetServicesStatuses]
AS
BEGIN

	SET NOCOUNT ON

	SELECT * FROM [ServiceStatuses]

END

GO