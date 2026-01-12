USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateServiceLogin')
	DROP PROCEDURE [dbo].UpdateServiceLogin
GO

create procedure UpdateServiceLogin
	@ServiceID as int,
	@LoginID as int,
	@Login varchar(50),
	@DescErrore  VARCHAR(500) = NULL OUTPUT,
	@Return INT = NULL OUTPUT
as

if exists (select * from [Services] where ServiceID = @ServiceID)
begin
UPDATE [Services]
   SET 
      [LoginID] = @LoginID
      ,[Login] = @Login      
 WHERE ServiceID = @ServiceID

 set @Return = 1
end
else
begin
	set @DescErrore = 'ServiceID not exist'
	set @Return = 1
end

GO



