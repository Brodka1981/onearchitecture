USE [ArubaCommSys]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

declare @Convention_Code varchar(10) = 'IMPFORUM18'

declare @Convention_ID int
select @Convention_ID = ConventionID from COMM_Conventions where ConventionCode = @Convention_Code 
 
 
--Inserimento convenzione fake import SPID Forum
if @Convention_ID is null
begin
    INSERT INTO [dbo].[COMM_Conventions]
           ([ConventionCode]
          ,[Description]
          ,[ActivatedOnUtc]
          ,[ExpiresOnUtc]
		  ,[ConventionTypeID])
     VALUES
           (@Convention_Code
           ,'SPID: Importazione Forum'
           ,'2018-01-01 00:00'
           ,'2019-12-31 00:00'
		   ,2)
end