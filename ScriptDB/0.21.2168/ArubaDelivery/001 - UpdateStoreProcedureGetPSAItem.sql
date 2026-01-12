USE [ArubaDelivery]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER   PROCEDURE [dbo].[GetPSAItem]
 (
  @Value NVARCHAR(200)
 )
AS
BEGIN

 SELECT TOP (1) [Id]
      ,[TicketId]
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
  WHERE [Value] = @Value
  ORDER BY [CreationDate] DESC
END
