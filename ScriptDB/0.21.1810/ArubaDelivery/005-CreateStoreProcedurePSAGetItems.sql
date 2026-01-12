USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



CREATE OR ALTER   PROCEDURE [dbo].[GetPSAItems]
(
	@TicketId VARCHAR(50),
	@Type VARCHAR(4)
)
AS
BEGIN

	SELECT [TicketId]
      ,[PSAProcessingStatusId]
      ,[Type]
      ,[Value]
      ,[ErrorDescription]
      ,[TicketCreationDate]
      ,[CreationDate]
      ,[LastUpdateDate]
      ,[ProcessingStartDate]
      ,[ProcessingEndDate]
      ,[ExpirationDate]
  FROM [ArubaDelivery].[dbo].[PSAItems]
  WHERE TicketId = @TicketId
  AND (@Type IS NULL OR [Type] = @Type)
END
GO