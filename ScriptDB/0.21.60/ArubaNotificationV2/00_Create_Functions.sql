SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'TF' AND name = 'fnSplitter')
	DROP FUNCTION dbo.fnSplitter
GO

CREATE Function [dbo].[fnSplitter] (
	@IDs VARCHAR(max),
	@Separator VARCHAR(20) )  
RETURNS @Tbl_IDs TABLE  (ID VARCHAR(500))  As  

BEGIN 
 -- AppEND comma
 SET @IDs =  @IDs + @Separator
 -- Indexes to keep the position of searching
 DECLARE @Pos1 INT
 DECLARE @pos2 INT
 
 -- Start from first character 
 SET @Pos1 = 1
 SET @Pos2 = 1

 WHILE @Pos1 < Len(@IDs)
 BEGIN
  SET @Pos1 = CHARINDEX(@Separator, @IDs, @Pos1)
  INSERT @Tbl_IDs SELECT CAST(SUBSTRING(@IDs, @Pos2, @Pos1 - @Pos2) AS VARCHAR(500))
  -- Go to next non comma character
  SET @Pos2 = @Pos1 + 1
  -- Search from the next charcater
  SET @Pos1 = @Pos1 + 1
 END 
 RETURN
END
GO

COMMIT
GO
