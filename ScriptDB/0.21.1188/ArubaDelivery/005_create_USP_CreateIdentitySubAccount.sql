USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (
        SELECT type_desc, type
        FROM sys.procedures
        WHERE NAME = 'CreateSpidIdentitySubAccount'
            AND type = 'P'
      )
     DROP PROCEDURE [dbo].[CreateSpidIdentitySubAccount]
GO

CREATE PROCEDURE [dbo].[CreateSpidIdentitySubAccount]
	@ServiceId INT,
	@Nome nvarchar(100),
	@ParentIdentityId nvarchar(100)
AS
BEGIN

	INSERT INTO [dbo].[SpidIdentitySubAccount]
           ([ServiceId]
           ,[Nome]
		   ,[ParentIdentityId]
		   )
     VALUES
           (@ServiceId
           ,@Nome
		   ,@ParentIdentityId
		   )
	
END
GO


