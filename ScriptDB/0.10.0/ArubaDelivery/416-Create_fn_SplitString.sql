USE [ArubaDelivery]
GO

/****** Object:  UserDefinedFunction [dbo].[fn_SplitString]    Script Date: 2015-04-14 11:43:13 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT *
           FROM   sys.objects
           WHERE  object_id = OBJECT_ID(N'[dbo].[fn_SplitString]')
                  AND type IN ( N'FN', N'IF', N'TF', N'FS', N'FT' ))
  DROP FUNCTION [dbo].[fn_SplitString]

GO 

Create FUNCTION [dbo].[fn_SplitString] ( @stringToSplit VARCHAR(MAX), @delimiterChar CHAR(1) )
RETURNS
 @returnList TABLE ([Item] [nvarchar] (500))
AS
BEGIN

 DECLARE @item NVARCHAR(255)
 DECLARE @pos INT

 WHILE CHARINDEX(@delimiterChar, @stringToSplit) > 0
 BEGIN
  SELECT @pos  = CHARINDEX(@delimiterChar, @stringToSplit)  
  SELECT @item = SUBSTRING(@stringToSplit, 1, @pos-1)

  INSERT INTO @returnList 
  SELECT @item

  SELECT @stringToSplit = SUBSTRING(@stringToSplit, @pos+1, LEN(@stringToSplit)-@pos)
 END

 INSERT INTO @returnList
 SELECT @stringToSplit

 RETURN
END

GO


