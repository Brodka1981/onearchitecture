USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (
        SELECT type_desc, type
        FROM sys.procedures
        WHERE NAME = 'GetSpidSubAccount'
            AND type = 'P'
      )
     DROP PROCEDURE [dbo].[GetSpidSubAccount]
GO

CREATE PROCEDURE [dbo].[GetSpidSubAccount]
	@ServiceID INT
AS
BEGIN
	
	select * from SpidIdentitySubAccount s where s.ServiceID = @ServiceID

END
GO


