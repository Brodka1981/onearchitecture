USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSpidIdentityTypes')
    DROP PROCEDURE [dbo].[GetSpidIdentityTypes]
GO


CREATE PROCEDURE [dbo].[GetSpidIdentityTypes] 
AS BEGIN 

select Id, Description from SpidIdentityTypes

END
GO


