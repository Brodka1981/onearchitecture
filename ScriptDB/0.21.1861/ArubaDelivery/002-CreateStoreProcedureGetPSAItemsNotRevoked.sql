USE [ArubaDelivery]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[GetPSAItemsNotRevoked]
 (
  @Type NVARCHAR(4)
 )
AS
BEGIN

 SELECT[Id]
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
  WHERE [PSAProcessingStatusId] != 9
  AND [Type] = @Type
END