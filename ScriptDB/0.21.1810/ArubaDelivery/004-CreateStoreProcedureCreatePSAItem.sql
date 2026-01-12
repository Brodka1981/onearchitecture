USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



CREATE OR ALTER   PROCEDURE [dbo].[CreatePSAItem]
(
	@TicketId nvarchar(50),
	@PSAProcessingStatusId int,
	@Type nvarchar(4),
	@Value nvarchar(50),
	@TicketCreationDate datetime,
	@CreationDate datetime,
	@LastUpdateDate datetime,
	@ExpirationDate datetime
)
AS
BEGIN

INSERT INTO [dbo].[PSAItems]
           ([TicketId]
           ,[PSAProcessingStatusId]
           ,[Type]
           ,[Value]
           ,[ErrorDescription]
           ,[TicketCreationDate]
           ,[CreationDate]
           ,[LastUpdateDate]
           ,[ProcessingStartDate]
           ,[ProcessingEndDate]
           ,[ExpirationDate])
     VALUES
           (@TicketId
           ,@PSAProcessingStatusId
           ,@Type
           ,@Value
           ,NULL
           ,@TicketCreationDate
           ,@CreationDate
           ,@LastUpdateDate
           ,NULL
           ,NULL
           ,@ExpirationDate)
END
GO


